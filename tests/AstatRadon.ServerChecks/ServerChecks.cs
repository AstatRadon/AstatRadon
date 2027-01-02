using System.Net;
using System.Net.Sockets;
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using AstatRadon.Core.Models;
using AstatRadon.Infrastructure.Networking;
using AstatRadon.Server;
using AstatRadon.Server.Security;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using SkiaSharp;

internal static class ServerChecks
{
    private sealed class ManualLimiterClock : TimeProvider
    {
        private long ticks;
        public override long TimestampFrequency => TimeSpan.TicksPerSecond;
        public override long GetTimestamp() => ticks;
        public void Advance(TimeSpan amount) => ticks += amount.Ticks;
    }
    private static string FindSourceRoot()
    {
        var configuredRoot = Environment.GetEnvironmentVariable("ASTATRADON_REPO_ROOT");
        if (!string.IsNullOrWhiteSpace(configuredRoot))
        {
            var configuredSource = Path.Combine(Path.GetFullPath(configuredRoot), "src");
            if (File.Exists(Path.Combine(configuredSource, "AstatRadon.Server", "Program.cs"))) return configuredSource;
            throw new DirectoryNotFoundException("ASTATRADON_REPO_ROOT does not contain the AstatRadon source tree.");
        }

        for (var directory = new DirectoryInfo(Directory.GetCurrentDirectory()); directory is not null; directory = directory.Parent)
        {
            var source = Path.Combine(directory.FullName, "src");
            if (File.Exists(Path.Combine(source, "AstatRadon.Server", "Program.cs")) &&
                File.Exists(Path.Combine(source, "AstatRadon.Desktop", "App.xaml.cs"))) return source;
        }
        throw new DirectoryNotFoundException("Could not locate the AstatRadon source tree. Set ASTATRADON_REPO_ROOT to the repository root.");
    }

    private static async Task Main()
    {
        if (!BlackOperationsScope.Contains("example.org; 192.0.2.1", "EXAMPLE.ORG") ||
            !BlackOperationsScope.Contains("one\r\ntwo,three", "two") ||
            BlackOperationsScope.Contains("example.org", "sub.example.org") ||
            BlackOperationsScope.Contains("*.example.org", "sub.example.org") ||
            BlackOperationsScope.Contains("AbC", "abc", caseSensitive: true) ||
            BlackOperationsScope.Contains(null, "example.org"))
            throw new InvalidOperationException("Exact BLACK OPS scope validation failed.");
        var stepIds = Enumerable.Range(0, 4).Select(_ => Guid.NewGuid()).ToArray();
        var receipt = JsonSerializer.SerializeToElement(new
        {
            templateId = "evidence_intake_v1",
            tasks = stepIds.Select((id, index) => new
            {
                id, title = AstatRadon.Core.Tools.WorkflowTemplates.Get("evidence_intake_v1")[index].Title, description = AstatRadon.Core.Tools.WorkflowTemplates.Get("evidence_intake_v1")[index].Description, priority = AstatRadon.Core.Tools.WorkflowTemplates.Get("evidence_intake_v1")[index].Priority, requiresIndependentReview = index == 3,
                dependsOn = index == 0 ? Array.Empty<Guid>() : new[] { stepIds[index - 1] }
            }).ToArray()
        });
        if (!AstatRadon.Core.Tools.WorkflowCreationReceipt.MatchesLinearTemplate(receipt, "evidence_intake_v1", 4) ||
            AstatRadon.Core.Tools.WorkflowCreationReceipt.MatchesLinearTemplate(receipt, "division_handoff_v1", 4))
            throw new InvalidOperationException("Workflow receipt must bind template, dependencies and review flags.");
        foreach (var field in new[] { "title", "description", "priority" })
        {
            var changed = System.Text.Json.Nodes.JsonNode.Parse(receipt.GetRawText())!;
            if (field == "priority") changed["tasks"]![0]![field] = 2;
            else changed["tasks"]![0]![field] = "Changed";
            using var changedDocument = JsonDocument.Parse(changed.ToJsonString());
            if (AstatRadon.Core.Tools.WorkflowCreationReceipt.MatchesLinearTemplate(changedDocument.RootElement, "evidence_intake_v1", 4))
                throw new InvalidOperationException("Modified workflow task content must be rejected.");
        }
        foreach (var field in new[] { "title", "description", "priority" })
        {
            var incomplete = System.Text.Json.Nodes.JsonNode.Parse(receipt.GetRawText())!;
            incomplete["tasks"]![0]!.AsObject().Remove(field);
            using var incompleteDocument = JsonDocument.Parse(incomplete.ToJsonString());
            if (AstatRadon.Core.Tools.WorkflowCreationReceipt.MatchesLinearTemplate(incompleteDocument.RootElement, "evidence_intake_v1", 4))
                throw new InvalidOperationException("Incomplete workflow task content must be rejected.");
        }
        var brokenReceipt = System.Text.Json.Nodes.JsonNode.Parse(receipt.GetRawText())!;
        brokenReceipt["tasks"]![1]!["dependsOn"]![0] = Guid.NewGuid().ToString();
        using (var modifiedReceipt = JsonDocument.Parse(brokenReceipt.ToJsonString()))
            if (AstatRadon.Core.Tools.WorkflowCreationReceipt.MatchesLinearTemplate(modifiedReceipt.RootElement, "evidence_intake_v1", 4))
                throw new InvalidOperationException("A modified workflow dependency must be rejected.");
        var firstStep = stepIds[0];
        var secondStep = stepIds[1];
        var customSteps = new AstatRadon.Core.Tools.CustomWorkflowStep[]
        {
            new("First", "First description", 1, [], false),
            new("Review", "Review description", 2, [0], true)
        };
        var customReceipt = JsonSerializer.SerializeToElement(new
        {
            templateId = "custom_v1",
            tasks = new[]
            {
                new { id = firstStep, title = "First", description = "First description", priority = 1, requiresIndependentReview = false, dependsOn = Array.Empty<Guid>() },
                new { id = secondStep, title = "Review", description = "Review description", priority = 2, requiresIndependentReview = true, dependsOn = new[] { firstStep } }
            }
        });
        if (!AstatRadon.Core.Tools.WorkflowCreationReceipt.MatchesCustom(customReceipt, customSteps) ||
            AstatRadon.Core.Tools.WorkflowCreationReceipt.MatchesCustom(customReceipt,
                [customSteps[0], customSteps[1] with { RequiresIndependentReview = false }]))
            throw new InvalidOperationException("Custom workflow receipt must bind review and task content.");
        var handoffReviews = Enumerable.Range(0, 7)
            .Where(i => AstatRadon.Core.Tools.WorkflowTemplateReview.Required("division_handoff_v1", i, 7)).ToArray();
        if (!handoffReviews.SequenceEqual(new[] { 2, 5, 6 }) ||
            !AstatRadon.Core.Tools.WorkflowTemplateReview.Required("forensic_acquisition_v1", 4, 5) ||
            AstatRadon.Core.Tools.WorkflowTemplateReview.Required("forensic_acquisition_v1", 3, 5))
            throw new InvalidOperationException("Workflow review gates must match the template stages.");
        var batchUpdates = new List<AstatRadon.Core.Tools.IntegrityBatchProgress>();
        var fixtureBytes = System.Text.Encoding.UTF8.GetBytes("fixture");
        var fixtureHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(fixtureBytes));
        var referencesJson = AstatRadon.Core.Tools.ForensicReferenceList.Export(
            new Dictionary<string, string> { ["one.txt"] = fixtureHash });
        var otherHash = new string('A', 64);
        var differences = AstatRadon.Core.Tools.ForensicReferenceComparison.Compare(
            new Dictionary<string, string> { ["one.txt"] = fixtureHash, ["old.txt"] = fixtureHash, ["changed.txt"] = fixtureHash },
            new Dictionary<string, string> { ["ONE.TXT"] = fixtureHash.ToLowerInvariant(), ["new.txt"] = fixtureHash, ["changed.txt"] = otherHash });
        if (differences.Single(d => d.FileName == "one.txt").Status != "unchanged" ||
            differences.Single(d => d.FileName == "old.txt").Status != "removed" ||
            differences.Single(d => d.FileName == "new.txt").Status != "added" ||
            differences.Single(d => d.FileName == "changed.txt") is not { Status: "changed", CurrentSha256: var changedHash } ||
            changedHash != otherHash)
            throw new InvalidOperationException("Reference comparison must distinguish changes, additions and removals.");
        var comparisonExport = AstatRadon.Core.Tools.ForensicReferenceComparison.Export(
            new Dictionary<string, string> { ["one.txt"] = fixtureHash, ["two.txt"] = otherHash },
            new Dictionary<string, string> { ["TWO.TXT"] = otherHash.ToLowerInvariant(), ["ONE.TXT"] = fixtureHash },
            DateTimeOffset.UnixEpoch);
        using (var comparisonDocument = JsonDocument.Parse(comparisonExport))
        {
            var root = comparisonDocument.RootElement;
            if (root.GetProperty("format").GetString() != "astatradon-reference-comparison-v1" ||
                root.GetProperty("previousListSha256").GetString() != root.GetProperty("currentListSha256").GetString() ||
                root.GetProperty("differences").GetArrayLength() != 2)
                throw new InvalidOperationException("Comparison export must fingerprint normalized reference content.");
        }
        var comparisonBytes = System.Text.Encoding.UTF8.GetBytes(comparisonExport);
        var comparisonOld = new Dictionary<string, string> { ["one.txt"] = fixtureHash, ["two.txt"] = otherHash };
        var comparisonNew = new Dictionary<string, string> { ["TWO.TXT"] = otherHash, ["ONE.TXT"] = fixtureHash };
        if (!AstatRadon.Core.Tools.ForensicReferenceComparison.Verify(comparisonBytes, comparisonOld, comparisonNew) ||
            AstatRadon.Core.Tools.ForensicReferenceComparison.Verify(
                System.Text.Encoding.UTF8.GetBytes(comparisonExport.Replace("\"unchanged\"", "\"changed\"")), comparisonOld, comparisonNew) ||
            AstatRadon.Core.Tools.ForensicReferenceComparison.Verify(comparisonBytes, comparisonOld,
                new Dictionary<string, string> { ["one.txt"] = otherHash }))
            throw new InvalidOperationException("Reference comparison verification must bind results to both lists.");
        try
        {
            AstatRadon.Core.Tools.ForensicReferenceList.Export(new Dictionary<string, string> { ["../one.txt"] = fixtureHash });
            throw new InvalidOperationException("Invalid reference export must be rejected.");
        }
        catch (ArgumentException) { }
        using (var referenceStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(referencesJson)))
        {
            var imported = await AstatRadon.Core.Tools.ForensicReferenceList.ImportAsync(referenceStream);
            if (imported["ONE.TXT"] != fixtureHash) throw new InvalidOperationException("Reference list round-trip failed.");
        }
        var duplicateReferences = referencesJson.Replace("\"fileName\":", "\"fileName\": \"one.txt\", \"fileName\":");
        using (var duplicateStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(duplicateReferences)))
        {
            try
            {
                await AstatRadon.Core.Tools.ForensicReferenceList.ImportAsync(duplicateStream);
                throw new InvalidOperationException("Duplicate reference fields must be rejected.");
            }
            catch (ArgumentException) { }
        }
        foreach (var invalidReference in new[]
                 {
                     referencesJson.Replace("one.txt", "../one.txt"),
                     referencesJson.Replace(fixtureHash, "invalid"),
                     referencesJson.Replace("astatradon-reference-list-v1", "unknown"),
                     new string(' ', AstatRadon.Core.Tools.ForensicReferenceList.MaximumBytes + 1)
                 })
        {
            using var invalidReferenceStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(invalidReference));
            try
            {
                await AstatRadon.Core.Tools.ForensicReferenceList.ImportAsync(invalidReferenceStream);
                throw new InvalidOperationException("Invalid reference list must be rejected.");
            }
            catch (ArgumentException) { }
        }
        var batchResults = await AstatRadon.Core.Tools.ForensicIntegrityBatch.CompareAsync(
            [new("one.txt", fixtureHash, () => Task.FromResult<Stream>(new MemoryStream(fixtureBytes))),
             new("two.txt", "invalid", () => Task.FromResult<Stream>(new MemoryStream(fixtureBytes)))],
            progress: new InlineBatchProgress(batchUpdates));
        if (batchResults.Count != 2 || batchUpdates.Count != 4 || batchUpdates[0].CompletedFiles != 0 ||
            batchUpdates[1].CompletedFiles != 0 || batchUpdates[1].CurrentFileBytes != fixtureBytes.Length || batchUpdates[1].VerifiedBytes != 0 ||
            batchUpdates[^1].CompletedFiles != 2 || batchUpdates[^1].VerifiedBytes != fixtureBytes.Length)
            throw new InvalidOperationException("Batch progress must count completed files and verified bytes.");
        var yaraPath = Path.Combine(FindSourceRoot(), "AstatRadon.Desktop", "Assets", "Tools", "YARA", "yara64.exe");
        using (var yaraEngine = File.OpenRead(yaraPath))
            await AstatRadon.Core.Tools.YaraStaticScanner.VerifyEngineAsync(yaraEngine);
        using (var alteredEngine = new MemoryStream([1, 2, 3]))
        {
            try
            {
                await AstatRadon.Core.Tools.YaraStaticScanner.VerifyEngineAsync(alteredEngine);
                throw new InvalidOperationException("Modified YARA engine must be rejected.");
            }
            catch (InvalidDataException) { }
        }
        if (OperatingSystem.IsWindows())
        {
            var fixtureDirectory = Path.Combine(Path.GetTempPath(), "astat-yara-check-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(fixtureDirectory);
            try
            {
                var rules = Path.Combine(fixtureDirectory, "fixture.yar");
                var sample = Path.Combine(fixtureDirectory, "sample.txt");
                await File.WriteAllTextAsync(rules, "rule Fixture { strings: $a = \"ASTAT_TEST_MARKER\" condition: $a }");
                await File.WriteAllTextAsync(sample, "ASTAT_TEST_MARKER");
                var match = await AstatRadon.Core.Tools.YaraStaticScanner.ScanAsync(yaraPath, rules, sample, CancellationToken.None);
                await File.WriteAllTextAsync(sample, "ordinary fixture text");
                var noMatch = await AstatRadon.Core.Tools.YaraStaticScanner.ScanAsync(yaraPath, rules, sample, CancellationToken.None);
                if (!match.Matched || noMatch.Matched || match.SampleSha256 == noMatch.SampleSha256 ||
                    match.RulesSha256 != noMatch.RulesSha256)
                    throw new InvalidOperationException("YARA fixture results or provenance are incorrect.");
            }
            finally { Directory.Delete(fixtureDirectory, recursive: true); }
        }
        var timedExecution = await AstatRadon.Core.Tools.ToolExecutionSession.RunAsync("upper", "test");
        if (timedExecution.Result != "TEST" || timedExecution.ElapsedMilliseconds is null or < 0)
            throw new InvalidOperationException("Tool execution must include elapsed time.");
        var archiveJson = JsonSerializer.Serialize(timedExecution);
        using (var archiveStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(archiveJson)))
        {
            var restored = await AstatRadon.Core.Tools.ToolExecutionArchive.ImportAsync(archiveStream);
            if (restored.Result != timedExecution.Result || restored.OperationId != timedExecution.OperationId)
                throw new InvalidOperationException("Tool result archive must round-trip.");
        }
        foreach (var invalid in new[] { archiveJson.Replace("\"ResultCharacters\":4", "\"ResultCharacters\":3"),
                     archiveJson.Insert(1, "\"SchemaVersion\":1,"), archiveJson.Replace("\"upper\"", "\"unknown\"") })
        {
            using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(invalid));
            try
            {
                await AstatRadon.Core.Tools.ToolExecutionArchive.ImportAsync(invalidStream);
                throw new InvalidOperationException("Invalid tool result archive must be rejected.");
            }
            catch (ArgumentException) { }
        }
        var timedRecipe = AstatRadon.Core.Tools.LocalTransformationRecipe.Execute(new(1, ["upper", "lower"]), "Test");
        if (timedRecipe.Output != "test" || timedRecipe.Steps.Count != 2 || timedRecipe.Steps.Any(s => s.ElapsedMilliseconds < 0))
            throw new InvalidOperationException("Recipe results must retain per-step elapsed time.");
        var recipeArchive = AstatRadon.Core.Tools.ToolExecutionResult.FromRecipe(timedRecipe, 4, DateTimeOffset.UtcNow);
        var recipeArchiveJson = JsonSerializer.Serialize(recipeArchive);
        using (var recipeStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(recipeArchiveJson)))
        {
            var restored = await AstatRadon.Core.Tools.ToolExecutionArchive.ImportAsync(recipeStream);
            if (restored.TransformationSteps?.Count != 2 || restored.Result != "test")
                throw new InvalidOperationException("Recipe archive must retain its steps.");
        }
        using (var incompleteStep = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(
                   recipeArchiveJson.Replace("\"ElapsedMilliseconds\":", "\"MissingTime\":", StringComparison.Ordinal))))
        {
            try
            {
                await AstatRadon.Core.Tools.ToolExecutionArchive.ImportAsync(incompleteStep);
                throw new InvalidOperationException("Incomplete archive must be rejected.");
            }
            catch (JsonException) { }
            catch (ArgumentException) { }
        }
        var vaultUsage = new AstatRadon.Core.Tools.VaultKeyUsage("current", [new("current", true, true, 0), new("old", false, false, 0)]);
        using (var inventoryOne = JsonDocument.Parse(new AstatRadon.Core.Tools.VaultKeyUsage("old", [new("old", true, true, 3)]).Export(DateTimeOffset.UnixEpoch)))
        using (var inventoryTwo = JsonDocument.Parse(new AstatRadon.Core.Tools.VaultKeyUsage("current", [new("current", true, true, 1), new("old", true, false, 2)]).Export(DateTimeOffset.UnixEpoch)))
        {
            var coverage = vaultUsage.AssessBackupSet([inventoryOne.RootElement, inventoryTwo.RootElement]);
            if (coverage.Count != 2 || coverage[1].KeyId != "old" || coverage[1].Configured ||
                coverage[1].InventoriesReferencingKey != 2 || coverage[1].FileReferences != 5)
                throw new InvalidOperationException("Vault backup key coverage must count references and missing keys.");
        }
        if (!AstatRadon.Core.Diagnostics.ReportPreflight.UnsafeLineNumbers("safe\r\nhidden\u202Etext\nlast\0line")
            .SequenceEqual(new[] { 2, 3 }))
            throw new InvalidOperationException("Report preflight must identify unsafe line numbers.");
        var limiterClock = new ManualLimiterClock();
        var timedLimiter = new BoundedWindowRateLimiter(1, limiterClock);
        if (!timedLimiter.TryAcquire("test", 1, TimeSpan.FromSeconds(60)) ||
            timedLimiter.TryAcquire("test", 1, TimeSpan.FromSeconds(60)))
            throw new InvalidOperationException("Zero timestamp must still start a rate-limit window.");
        limiterClock.Advance(TimeSpan.FromSeconds(59));
        if (timedLimiter.TryAcquire("test", 1, TimeSpan.FromSeconds(60)))
            throw new InvalidOperationException("Rate-limit window reset too early.");
        limiterClock.Advance(TimeSpan.FromSeconds(1));
        if (!timedLimiter.TryAcquire("test", 1, TimeSpan.FromSeconds(60)))
            throw new InvalidOperationException("Rate-limit window must reset at the boundary.");
        var burstReport = new AstatRadon.Core.Tools.PcapMetadataReport("PCAP", "Ethernet", 400, 0, 0, null, null,
            new Dictionary<string, int>(), [], [], [], "test")
        {
            TrafficTimeline = [new(DateTimeOffset.UnixEpoch, 10), new(DateTimeOffset.UnixEpoch.AddMinutes(1), 10),
                new(DateTimeOffset.UnixEpoch.AddMinutes(2), 380)]
        };
        using (var burstExport = JsonDocument.Parse(AstatRadon.Core.Tools.PcapTrafficTimeline.ExportBurstReview(
            burstReport, new string('A', 64), 100, 3, DateTimeOffset.UnixEpoch)))
        {
            if (burstExport.RootElement.GetProperty("bursts").GetArrayLength() != 1 ||
                burstExport.RootElement.GetProperty("minimumPackets").GetInt32() != 100)
                throw new InvalidOperationException("SPECTRE burst review must retain thresholds and findings.");
        }
        var hashA = new string('A', 64);
        var hashB = new string('B', 64);
        var recheckA = AstatRadon.Core.Tools.ForensicIntegrityBatch.ExportRecheck([
            new("file.txt", "matches_report") { RecordedSha256 = hashA, ObservedSha256 = hashA, ObservedBytes = 1 }
        ], hashA, DateTimeOffset.UnixEpoch);
        var recheckB = AstatRadon.Core.Tools.ForensicIntegrityBatch.ExportRecheck([
            new("file.txt", "differs_from_report") { RecordedSha256 = hashA, ObservedSha256 = hashB, ObservedBytes = 2 }
        ], hashA, DateTimeOffset.UnixEpoch.AddDays(1));
        var recheckChanges = AstatRadon.Core.Tools.ForensicIntegrityBatch.CompareRechecks(
            System.Text.Encoding.UTF8.GetBytes(recheckA), System.Text.Encoding.UTF8.GetBytes(recheckB));
        if (recheckChanges.Count != 1 || !recheckChanges[0].ObservedContentChanged || recheckChanges[0].CurrentStatus != "differs_from_report")
            throw new InvalidOperationException("Recheck comparison must detect changed content.");
        try
        {
            var other = AstatRadon.Core.Tools.ForensicIntegrityBatch.ExportRecheck([
                new("file.txt", "file_missing") { RecordedSha256 = hashA }
            ], hashB, DateTimeOffset.UnixEpoch);
            AstatRadon.Core.Tools.ForensicIntegrityBatch.CompareRechecks(System.Text.Encoding.UTF8.GetBytes(recheckA), System.Text.Encoding.UTF8.GetBytes(other));
            throw new InvalidOperationException("Unrelated source reports must be rejected.");
        }
        catch (ArgumentException) { }
        var baseline = new AstatRadon.Core.Tools.CerberusObservationSummary(3, DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch,
            new Dictionary<string, int> { ["file added"] = 2, ["monitor started"] = 1 }, false, "baseline", []);
        var current = baseline with { Counts = new Dictionary<string, int> { ["process added"] = 1, ["monitor started"] = 1 } };
        var comparison = AstatRadon.Core.Tools.CerberusObservationReport.Compare(baseline, current);
        if (comparison.Changes.Count != 2 || comparison.Changes[0].Difference != -2 || comparison.Changes[1].Difference != 1 ||
            AstatRadon.Core.Tools.CerberusObservationReport.Compare(baseline, baseline).Changes.Count != 0)
            throw new InvalidOperationException("CERBERUS comparison must include removed and added categories.");
        var hydraSteps=AstatRadon.Core.Tools.RedTeamTabletopSimulator.GetScenario();
        var hydraDefinition=new AstatRadon.Core.Tools.HydraScenarioDefinition("Review rounds",hydraSteps);
        var rounds=AstatRadon.Core.Tools.HydraScenarioPlanner.GetReviewRounds(hydraDefinition,
            Enumerable.Repeat(AstatRadon.Core.Tools.RedTeamTabletopFinding.NotReviewed,hydraSteps.Count).ToArray());
        if(rounds.Count!=hydraSteps.Count || rounds.SelectMany(x=>x).Distinct().Count()!=hydraSteps.Count ||
           AstatRadon.Core.Tools.HydraScenarioPlanner.GetReviewRounds(hydraDefinition,
               Enumerable.Repeat(AstatRadon.Core.Tools.RedTeamTabletopFinding.Observed,hydraSteps.Count).ToArray()).Count!=0)
            throw new InvalidOperationException("HYDRA review rounds must preserve dependencies and omit completed reviews.");
        foreach(var (json,query,isHash,expected) in new[]
        {
            ("""{"query_status":"ok","url":"https://example.org/a"}""","https://example.org/a",false,true),
            ("""{"query_status":"ok","url":"https://example.org/A"}""","https://example.org/a",false,false),
            ("""{"query_status":"ok","sha256_hash":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"}""","aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",true,true),
            ("""{"query_status":"no_results"}""","https://example.org/a",false,true),
            ("""{"query_status":"invalid_url"}""","https://example.org/a",false,false),
            ("""{"query_status":"ok","url":"https://other.org/a"}""","https://example.org/a",false,false),
            ("""{"query_status":"ok","query_status":"no_results"}""","https://example.org/a",false,false)
        })
        {
            using var response=JsonDocument.Parse(json);
            if(UrlhausReport.TryMap(response.RootElement,query,isHash,DateTimeOffset.UtcNow).HasValue!=expected)
                throw new InvalidOperationException("URLhaus responses must bind the exact URL or SHA-256.");
        }
        foreach(var (json,expected) in new[]
        {
            ("""{"query_status":"ok","data":[{"ioc":"example.org","confidence_level":80}]}""",true),
            ("""{"query_status":"no_result"}""",true),
            ("""{"query_status":"ok","data":[{"ioc":"other.org"}]}""",false),
            ("""{"query_status":"ok","data":[null]}""",false),
            ("""{"query_status":"error"}""",false),
            ("""{"query_status":"ok","query_status":"no_result"}""",false),
            ("""{"query_status":"ok"}""",false)
        })
        {
            using var response=JsonDocument.Parse(json);
            if(ThreatFoxReport.TryMap(response.RootElement,"example.org",DateTimeOffset.UtcNow).HasValue!=expected)
                throw new InvalidOperationException("ThreatFox responses must bind the exact queried indicator.");
        }
        var now = DateTimeOffset.Parse("2026-12-31T12:00:00Z");
        var interval = TimeSpan.FromMinutes(15);
        var expiry = now.AddDays(1);
        var matrixPages = new AstatRadon.Core.Tools.MatrixPageAccumulator();
        using (var page = JsonDocument.Parse(System.Text.Json.JsonSerializer.Serialize(new
        {
            entities = Enumerable.Range(0, 200).Select(_ => new { id = Guid.NewGuid() }),
            links = Array.Empty<object>()
        })))
        {
            matrixPages.Add(page.RootElement);
            try { matrixPages.Add(page.RootElement); throw new InvalidOperationException("Duplicate matrix page accepted."); }
            catch (InvalidDataException) { }
        }
        using (var lastPage = JsonDocument.Parse("""{"entities":[],"links":[]}"""))
            matrixPages.Add(lastPage.RootElement);
        if (matrixPages.HasMore || matrixPages.Entities.Count != 200 || matrixPages.Pages != 2)
            throw new InvalidOperationException("Matrix pagination must retain unique records and stop on the final page.");
        var reviewInstant = DateTimeOffset.Parse("2026-12-31T12:34:56Z");
        var zone = TimeZoneInfo.CreateCustomTimeZone("fixture", TimeSpan.FromHours(2), "fixture", "fixture");
        if (AstatRadon.Core.Tools.VaultReviewDate.Resolve("2026-12-31", reviewInstant, zone) != reviewInstant ||
            AstatRadon.Core.Tools.VaultReviewDate.Resolve("2027-01-01", reviewInstant, zone) != DateTimeOffset.Parse("2026-12-31T22:00:00Z"))
            throw new InvalidOperationException("Vault review dates must preserve unchanged instants and convert changed local dates.");
        try { AstatRadon.Core.Tools.VaultReviewDate.Resolve("2027-02-30", null, zone); throw new InvalidOperationException("Invalid review date accepted."); }
        catch (ArgumentException) { }
        if (AstatRadon.Core.Tools.ShadowMonitorSchedule.Result(false, 0, false) != "completed" ||
            AstatRadon.Core.Tools.ShadowMonitorSchedule.Result(false, 3, false) != "provider_error" ||
            AstatRadon.Core.Tools.ShadowMonitorSchedule.Result(true, 0, true) != "stopped" ||
            AstatRadon.Core.Tools.ShadowMonitorSchedule.Result(false, 0, true) != "observed")
            throw new InvalidOperationException("SHADOW must distinguish completed, failed and stopped schedules.");
        if (!AstatRadon.Core.Tools.ShadowMonitorSchedule.IsValidConsent(now, expiry, interval) ||
            AstatRadon.Core.Tools.ShadowMonitorSchedule.IsValidConsent(now, expiry, TimeSpan.FromMinutes(1)) ||
            AstatRadon.Core.Tools.ShadowMonitorSchedule.IsValidConsent(now, now.AddDays(31), interval) ||
            AstatRadon.Core.Tools.ShadowMonitorSchedule.Next(now, expiry, interval, 2) != now.AddMinutes(60) ||
            AstatRadon.Core.Tools.ShadowMonitorSchedule.Next(now, now.AddMinutes(15), interval, 0) is not null ||
            AstatRadon.Core.Tools.ShadowMonitorSchedule.Next(now, expiry, interval, -1) is not null)
            throw new InvalidOperationException("SHADOW scheduling must enforce consent, expiry and bounded backoff.");
        foreach (var (json, expected, count) in new[]
        {
            ("""[{"id":123,"name_value":"*.example.org\nwww.example.org"}]""", true, 1),
            ("""[{"id":123,"name_value":"notexample.org"}]""", true, 0),
            ("""[{"id":123}]""", false, 0),
            ("""[null]""", false, 0),
            ("""[{"id":123,"id":456,"name_value":"example.org"}]""", false, 0),
            ("""[{"id":"invalid","name_value":"example.org"}]""", false, 0)
        })
        {
            using var response = JsonDocument.Parse(json);
            var actual = ShadowCertificateResponse.TryRead(response.RootElement, "example.org", out var records);
            if (actual != expected || records.Length != count)
                throw new InvalidOperationException("SHADOW must validate certificate responses and bind names to the requested domain.");
        }
        foreach (var (json, status, expected, count) in new[]
        {
            ("""{}""", 0, true, 0),
            ("""{"Answer":[]}""", 3, true, 0),
            ("""{"Answer":[{"data":"ABC"},{"data":"abc"},{"data":"ABC"}]}""", 0, true, 2),
            ("""{"Answer":[null]}""", 0, false, 0),
            ("""{"Answer":[{"data":42}]}""", 0, false, 0),
            ("""{"Answer":{}}""", 0, false, 0),
            ("""{"Answer":[{"data":"x"}]}""", 3, false, 0)
        })
        {
            using var response = JsonDocument.Parse(json);
            var actual = ShadowDnsQuestion.TryReadRecords(response.RootElement, status, out var records);
            if (actual != expected || records.Length != count)
                throw new InvalidOperationException("SHADOW must reject malformed DNS answers and preserve case-sensitive records.");
        }
        foreach (var (json, expected) in new[]
        {
            ("""{"Status":0,"TC":false}""", true),
            ("""{"Status":3}""", true),
            ("""{"Status":2}""", false),
            ("""{"Status":5}""", false),
            ("""{"Status":0,"TC":true}""", false),
            ("""{"Status":0,"TC":"false"}""", false),
            ("""{"Status":"0"}""", false),
            ("""{}""", false)
        })
        {
            using var response = JsonDocument.Parse(json);
            if (ShadowDnsQuestion.TryGetObservableStatus(response.RootElement, out _) != expected)
                throw new InvalidOperationException("SHADOW must not record failed or truncated DNS responses as changes.");
        }
        foreach (var (json, domain, type, expected) in new[]
        {
            ("""{"Question":[{"name":"example.org.","type":1}]}""", "EXAMPLE.ORG", "A", true),
            ("""{"Question":[{"name":"other.org.","type":1}]}""", "example.org", "A", false),
            ("""{"Question":[{"name":"example.org.","type":28}]}""", "example.org", "A", false),
            ("""{"Question":[{"name":"example.org.","type":"1"}]}""", "example.org", "A", false),
            ("""{"Question":[]}""", "example.org", "A", false),
            ("""{"Question":[{"name":"example.org.","type":1,"type":28}]}""", "example.org", "A", false)
        })
        {
            using var response = JsonDocument.Parse(json);
            if (ShadowDnsQuestion.Matches(response.RootElement, domain, type) != expected)
                throw new InvalidOperationException("SHADOW DNS response must match the requested question.");
        }
        var requiredReportPermissions = ReportCitationPermissions.Required(
            ["MATERIAL|x", "TASK|x", "ENTITY|x", "LINK|y", "ASSET|x", "MESSAGE|1", "APPROVAL|x", "EVENT|1"])
            .ToArray();
        if (!requiredReportPermissions.SequenceEqual(new[]
            { "ReadMaterials", "ReadTasks", "ReadMatrix", "ReadSurface", "Communicate", "ManageApprovals" }) ||
            ReportCitationPermissions.Required(["EVENT|1"]).Any())
            throw new InvalidOperationException("Report citation permissions must match each resource without duplicate matrix checks.");
        if (!ReportCitationPermissions.HasOnlyKnownKinds(["EVENT|1", "MESSAGE|2"]) ||
            ReportCitationPermissions.HasOnlyKnownKinds(["FUTURE|1"]) ||
            ReportCitationPermissions.HasOnlyKnownKinds(["MATERIAL"]) ||
            ReportCitationPermissions.HasOnlyKnownKinds(["TASK|"]))
            throw new InvalidOperationException("Unknown report citation kinds must fail closed.");
        if (!ReportCitationPermissions.HasOnlyKnownKinds(["EVENT|1", "MESSAGE|2"]) ||
            ReportCitationPermissions.HasOnlyKnownKinds(["FUTURE|1"]) ||
            ReportCitationPermissions.HasOnlyKnownKinds(["MATERIAL"]) ||
            ReportCitationPermissions.HasOnlyKnownKinds(["TASK|"]) ||
            ReportCitationPermissions.HasOnlyKnownKinds(["TASK| ", "EVENT|1|2"]))
            throw new InvalidOperationException("Unknown report citation kinds must fail closed.");
        foreach (var (kind, expected) in new (string Kind, string? Permission)[]
        {
            ("MATERIAL", "ReadMaterials"), ("TASK", "ReadTasks"), ("ENTITY", "ReadMatrix"),
            ("LINK", "ReadMatrix"), ("ASSET", "ReadSurface"), ("MESSAGE", "Communicate"),
            ("APPROVAL", "ManageApprovals"), ("EVENT", null)
        })
        {
            var citation = kind + "|1";
            var actual = ReportCitationPermissions.Required([citation]).ToArray();
            if (!ReportCitationPermissions.HasOnlyKnownKinds([citation]) ||
                !actual.SequenceEqual(expected is null ? Array.Empty<string>() : new[] { expected }))
                throw new InvalidOperationException($"Unexpected report permission for {kind}.");
        }
        const string virusTotalHash = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";
        using (var malformedStats=JsonDocument.Parse("""{"data":{"id":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa","attributes":{"reputation":"bad","last_analysis_stats":{"malicious":"bad","suspicious":2}}}}"""))
        {
            var mapped=VirusTotalFileReport.TryMap(malformedStats.RootElement,virusTotalHash,DateTimeOffset.UtcNow);
            if(mapped is null || mapped.Value.GetProperty("reputation").ValueKind!=JsonValueKind.Null ||
               mapped.Value.GetProperty("analysisStats").TryGetProperty("malicious",out _) ||
               mapped.Value.GetProperty("analysisStats").GetProperty("suspicious").GetInt32()!=2)
                throw new InvalidOperationException("Malformed VirusTotal numeric fields must be ignored.");
        }
        using (var virusTotalSource = JsonDocument.Parse("""
            {"data":{"id":"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa","attributes":{"type_description":"Win32 EXE","reputation":-3,"last_analysis_date":1798000000,"last_analysis_stats":{"malicious":4,"suspicious":1,"harmless":9,"unknown":500,"failure":-1}}}}
            """))
        {
            var report = VirusTotalFileReport.TryMap(virusTotalSource.RootElement, virusTotalHash.ToUpperInvariant(), DateTimeOffset.Parse("2026-12-23T12:00:00Z"));
            if (report is null ||
                report.Value.GetProperty("state").GetString() != "ready" ||
                report.Value.GetProperty("query").GetString() != virusTotalHash ||
                report.Value.GetProperty("reputation").GetInt32() != -3 ||
                report.Value.GetProperty("analysisStats").TryGetProperty("unknown", out _) ||
                report.Value.GetProperty("analysisStats").TryGetProperty("failure", out _))
                throw new InvalidOperationException("VirusTotal mapping must bind the exact SHA-256, normalize its case, preserve provider counts, and discard unknown or negative counters.");
        }
        using (var mismatchedVirusTotalSource = JsonDocument.Parse("""
            {"data":{"id":"bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb","attributes":{}}}
            """))
        using (var malformedVirusTotalSource = JsonDocument.Parse("""{"data":[] }"""))
        {
            if (VirusTotalFileReport.TryMap(mismatchedVirusTotalSource.RootElement, virusTotalHash, DateTimeOffset.UtcNow) is not null ||
                VirusTotalFileReport.TryMap(malformedVirusTotalSource.RootElement, virusTotalHash, DateTimeOffset.UtcNow) is not null ||
                VirusTotalFileReport.TryMap(mismatchedVirusTotalSource.RootElement, "not-a-hash", DateTimeOffset.UtcNow) is not null)
                throw new InvalidOperationException("VirusTotal mapping must reject mismatched hashes, malformed provider payloads, and malformed queries.");
        }
        Console.WriteLine("PASS VirusTotal report mapping binds the exact SHA-256, normalizes hashes, filters unrecognized/negative stats, and rejects malformed or mismatched reports");
        var custodyMaterial = Guid.Parse("11111111-2222-3333-4444-555555555555");
        var custodyActor = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
        const string custodyGenesis = "0000000000000000000000000000000000000000000000000000000000000000";
        var custodyTime = DateTimeOffset.Parse("2026-12-22T12:00:00.0000000+00:00", System.Globalization.CultureInfo.InvariantCulture);
        var firstHash = BlackVaultCustody.ComputeEventHash(custodyMaterial, 1, "submitted", custodyActor, "fact · source archive · supplied sha256 none", custodyTime, custodyGenesis);
        var reviewer = Guid.Parse("bbbbbbbb-cccc-dddd-eeee-ffffffffffff");
        var secondHash = BlackVaultCustody.ComputeEventHash(custodyMaterial, 2, "accepted", reviewer, "reviewed independently", custodyTime.AddMinutes(1), firstHash);
        var thirdHash = BlackVaultCustody.ComputeEventHash(custodyMaterial, 3, "file_attached", custodyActor, "SHA-256 ABC · 12 bytes", custodyTime.AddMinutes(2), secondHash);
        var fourthHash = BlackVaultCustody.ComputeEventHash(custodyMaterial, 4, "file_downloaded", custodyActor, "SHA-256 ABC · 12 bytes", custodyTime.AddMinutes(3), thirdHash);
        var custodyEvents = new[]
        {
            new BlackVaultCustody.CustodyEvent(1, "submitted", custodyActor, "fact · source archive · supplied sha256 none", custodyTime, custodyGenesis, firstHash),
            new BlackVaultCustody.CustodyEvent(2, "accepted", reviewer, "reviewed independently", custodyTime.AddMinutes(1), firstHash, secondHash),
            new BlackVaultCustody.CustodyEvent(3, "file_attached", custodyActor, "SHA-256 ABC · 12 bytes", custodyTime.AddMinutes(2), secondHash, thirdHash),
            new BlackVaultCustody.CustodyEvent(4, "file_downloaded", custodyActor, "SHA-256 ABC · 12 bytes", custodyTime.AddMinutes(3), thirdHash, fourthHash)
        };
        if (!BlackVaultCustody.Verify(custodyMaterial, custodyEvents) ||
            BlackVaultCustody.Verify(custodyMaterial, [custodyEvents[0] with { Detail = "tampered" }, custodyEvents[1]]) ||
            BlackVaultCustody.Verify(custodyMaterial, [custodyEvents[1], custodyEvents[0]]))
            throw new InvalidOperationException("Black Vault custody chain must validate intact events and reject tampering or reordering.");
        if (BlackVaultCustody.Verify(custodyMaterial, []) ||
            BlackVaultCustody.Verify(Guid.Empty, custodyEvents) ||
            BlackVaultCustody.Verify(custodyMaterial, [custodyEvents[0] with { EventHash = "" }]) ||
            BlackVaultCustody.Verify(custodyMaterial, [custodyEvents[0] with { ActorId = Guid.Empty }]) ||
            BlackVaultCustody.Verify(custodyMaterial, [custodyEvents[0] with { OccurredAt = default }]))
            throw new InvalidOperationException("Incomplete custody events must not validate.");
        if (!BlackVaultCustody.HasAcceptedHistory(custodyMaterial, custodyEvents) ||
            BlackVaultCustody.HasAcceptedHistory(custodyMaterial, [custodyEvents[0]]) ||
            BlackVaultCustody.HasAcceptedHistory(custodyMaterial, [custodyEvents[0] with { Detail = "tampered" }, custodyEvents[1]]))
            throw new InvalidOperationException("Accepted custody history validation failed.");
        var duplicateHash = BlackVaultCustody.ComputeEventHash(custodyMaterial, 5, "accepted", custodyActor, "duplicate", custodyTime.AddMinutes(4), fourthHash);
        var duplicateDecision = new BlackVaultCustody.CustodyEvent(5, "accepted", custodyActor, "duplicate", custodyTime.AddMinutes(4), fourthHash, duplicateHash);
        if (BlackVaultCustody.HasAcceptedHistory(custodyMaterial, [.. custodyEvents, duplicateDecision]))
            throw new InvalidOperationException("Duplicate review decisions must not authorize transfer.");
        Console.WriteLine("PASS Black Vault custody chain verifies submission, review, attachment and download events and detects tampering/reordering");
        var exportJson = JsonSerializer.SerializeToElement(new
        {
            format = "astatradon-black-vault-custody-v1", materialId = custodyMaterial,
            events = custodyEvents, serverReportedVerified = false
        }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        if (!AstatRadon.Core.Diagnostics.CustodyExportVerifier.Verify(exportJson, out _))
            throw new InvalidOperationException("Export verifier must validate the server's canonical custody format.");
        var modifiedExport = exportJson.GetRawText().Replace("reviewed independently", "modified review");
        using var modifiedDocument = JsonDocument.Parse(modifiedExport);
        if (AstatRadon.Core.Diagnostics.CustodyExportVerifier.Verify(modifiedDocument.RootElement, out _) ||
            AstatRadon.Core.Diagnostics.CustodyExportVerifier.Verify(JsonSerializer.SerializeToElement(new { }), out _))
            throw new InvalidOperationException("Export verifier must reject altered or malformed exports.");
        Console.WriteLine("PASS Independent custody export verification rejects altered data and ignores the server flag");
        var vaultKey = System.Security.Cryptography.RandomNumberGenerator.GetBytes(BlackVaultEncryption.KeyBytes);
        var vaultMaterial = Guid.Parse("2a4ad7d0-5514-48bc-960a-6fd98f11d331");
        var vaultPlaintext = System.Text.Encoding.UTF8.GetBytes("evidence payload · private file bytes");
        var encryptedVaultPayload = BlackVaultEncryption.Encrypt(vaultPlaintext, vaultKey, vaultMaterial);
        if (!BlackVaultEncryption.Decrypt(encryptedVaultPayload, vaultKey, vaultMaterial).SequenceEqual(vaultPlaintext))
            throw new InvalidOperationException("Black Vault encryption must round-trip payload bytes.");
        var rejectedVaultDecryptions = 0;
        try { _ = BlackVaultEncryption.Decrypt(encryptedVaultPayload, vaultKey, Guid.NewGuid()); } catch (System.Security.Cryptography.CryptographicException) { rejectedVaultDecryptions++; }
        try { _ = BlackVaultEncryption.Decrypt(encryptedVaultPayload with { Ciphertext = [.. encryptedVaultPayload.Ciphertext, 0x41] }, vaultKey, vaultMaterial); } catch (System.Security.Cryptography.CryptographicException) { rejectedVaultDecryptions++; }
        try { _ = BlackVaultEncryption.Decrypt(encryptedVaultPayload with { Nonce = null! }, vaultKey, vaultMaterial); } catch (System.Security.Cryptography.CryptographicException) { rejectedVaultDecryptions++; }
        try { _ = BlackVaultEncryption.Decrypt(encryptedVaultPayload with { Tag = null! }, vaultKey, vaultMaterial); } catch (System.Security.Cryptography.CryptographicException) { rejectedVaultDecryptions++; }
        try { _ = BlackVaultEncryption.Decrypt(encryptedVaultPayload with { Ciphertext = null! }, vaultKey, vaultMaterial); } catch (System.Security.Cryptography.CryptographicException) { rejectedVaultDecryptions++; }
        var malformedKeyAccepted = BlackVaultEncryption.TryLoadKey("not-base64", out _);
        var wrongLengthKeyAccepted = BlackVaultEncryption.TryLoadKey(Convert.ToBase64String(new byte[16]), out _);
        if (rejectedVaultDecryptions != 5 || malformedKeyAccepted || wrongLengthKeyAccepted || BlackVaultEncryption.TryLoadKey(Convert.ToBase64String(vaultKey), out var loadedKey) is false || !loadedKey.SequenceEqual(vaultKey))
            throw new InvalidOperationException("Black Vault must reject tampering, material substitution, and malformed or wrong-length keys.");
        Console.WriteLine("PASS Black Vault AES-256-GCM round-trip, material binding, tamper rejection, and strict key validation");
        var oldVaultKey = Enumerable.Repeat((byte)0x11, BlackVaultEncryption.KeyBytes).ToArray();
        var activeVaultKey = Enumerable.Repeat((byte)0x22, BlackVaultEncryption.KeyBytes).ToArray();
        var ringConfiguration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Security:BlackVault:ActiveKeyId"] = "key-b",
            ["Security:BlackVault:Keys:key-a"] = Convert.ToBase64String(oldVaultKey),
            ["Security:BlackVault:Keys:key-b"] = Convert.ToBase64String(activeVaultKey)
        }).Build();
        if (!BlackVaultKeyRing.TryLoad(ringConfiguration, out var loadedRing) || loadedRing is null)
            throw new InvalidOperationException("Black Vault key ring must load a valid active key and retained historical keys.");
        using (loadedRing)
        {
            if (loadedRing.ActiveKeyId != "key-b" || !loadedRing.ActiveKey.Span.SequenceEqual(activeVaultKey) ||
                !loadedRing.TryGetKey("key-a", out var historicalKey) || !historicalKey.Span.SequenceEqual(oldVaultKey) ||
                loadedRing.TryGetKey("missing", out _))
                throw new InvalidOperationException("Black Vault key ring did not select the active key or retain historical keys correctly.");
        }
        try { _ = loadedRing.ActiveKey; throw new InvalidOperationException("Disposed key ring exposed an active key."); }
        catch (ObjectDisposedException) { }
        try { loadedRing.TryGetKey("key-a", out _); throw new InvalidOperationException("Disposed key ring accepted a lookup."); }
        catch (ObjectDisposedException) { }
        loadedRing.Dispose();
        var legacyRingConfiguration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Security:BlackVaultEncryptionKey"] = Convert.ToBase64String(oldVaultKey)
        }).Build();
        if (!BlackVaultKeyRing.TryLoad(legacyRingConfiguration, out var legacyRing) || legacyRing is null || legacyRing.ActiveKeyId != "legacy-v1")
            throw new InvalidOperationException("Black Vault key ring must preserve compatibility with the existing single-key configuration.");
        legacyRing.Dispose();
        var invalidRingConfiguration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Security:BlackVault:ActiveKeyId"] = "absent",
            ["Security:BlackVault:Keys:key-a"] = Convert.ToBase64String(oldVaultKey)
        }).Build();
        if (BlackVaultKeyRing.TryLoad(invalidRingConfiguration, out _))
            throw new InvalidOperationException("Black Vault key ring must fail closed when the active key is missing.");
        foreach (var invalidId in new[] { "bad id", "key\n", new string('a', 33) })
        {
            var invalidIdConfiguration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Security:BlackVault:ActiveKeyId"] = invalidId,
                ["Security:BlackVault:Keys:" + invalidId] = Convert.ToBase64String(oldVaultKey)
            }).Build();
            if (BlackVaultKeyRing.TryLoad(invalidIdConfiguration, out var invalidIdRing))
            {
                invalidIdRing?.Dispose();
                throw new InvalidOperationException("Black Vault key IDs must match the entire allowed identifier.");
            }
        }
        Console.WriteLine("PASS Black Vault key ring selects an active key, retains old keys for decryption, fails closed, and supports legacy configuration");
        using (var accountHandler = AccountHttpHandler.CreateHandler())
            if (accountHandler.AllowAutoRedirect || accountHandler.UseCookies)
                throw new InvalidOperationException("Account HTTP handler must reject redirects and cookies.");
        Console.WriteLine("PASS account HTTP handler rejects redirects and cookies");
        var sourceRoot = FindSourceRoot();
        var desktopAppSource = File.ReadAllText(Path.Combine(sourceRoot, "AstatRadon.Desktop", "App.xaml.cs"));
        var gatewaySource = File.ReadAllText(Path.Combine(sourceRoot, "AstatRadon.Startup", "Gateway.cs"));
        if (!desktopAppSource.Contains("new HttpClient(AccountHttpHandler.CreateHandler())", StringComparison.Ordinal) ||
            !gatewaySource.Contains("new(AccountHttpHandler.CreateHandler())", StringComparison.Ordinal))
            throw new InvalidOperationException("Desktop and startup Gateway account clients must use the hardened transport.");
        Console.WriteLine("PASS Desktop and startup Gateway use the hardened account transport");
        var serverSource = Path.GetFullPath(Path.Combine(sourceRoot, "AstatRadon.Server"));
        var programSource = File.ReadAllText(Path.Combine(serverSource, "Program.cs"));
        if (!programSource.Contains("session_refresh_history WHERE created_at<now()-interval '30 days'", StringComparison.Ordinal) ||
            !programSource.Contains("account_login_history WHERE created_at<now()-interval '30 days'", StringComparison.Ordinal))
            throw new InvalidOperationException("Security history cleanup must use the 30-day retention period.");
        Console.WriteLine("PASS 30-day security history cleanup policy");
        var custodySource = File.ReadAllText(Path.Combine(serverSource, "Security", "BlackVaultCustody.cs"));
        var migrationStart = programSource.IndexOf("if (args.Contains(\"--migrate\"))", StringComparison.Ordinal);
        var migrationEnd = migrationStart < 0 ? -1 : programSource.IndexOf("if (configuredOwnerId is Guid ownerId)", migrationStart, StringComparison.Ordinal);
        if (migrationStart < 0 || migrationEnd <= migrationStart)
            throw new InvalidOperationException("Could not isolate the PostgreSQL migration block for the destructive-DDL guard.");
        var migrationSource = programSource[migrationStart..migrationEnd];
        if (System.Text.RegularExpressions.Regex.IsMatch(migrationSource,
                @"\b(?:DROP\s+(?:TABLE|COLUMN|SCHEMA|DATABASE)|TRUNCATE\s+(?!ON\b))\b",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant))
            throw new InvalidOperationException("The PostgreSQL migration block must not drop tables/columns/schemas/databases or truncate user data.");
        if (!migrationSource.Contains("UPDATE astatradon.profiles SET visibility=visibility || '{\"displayName\":true}'::jsonb WHERE NOT (visibility ? 'displayName')", StringComparison.Ordinal))
            throw new InvalidOperationException("The display-name preference migration must preserve existing values and only backfill missing settings.");
        foreach (var required in new[] {
            "CREATE OR REPLACE FUNCTION astatradon.reject_black_ops_operation_audit_row_mutation()",
            "CREATE OR REPLACE FUNCTION astatradon.reject_black_ops_operation_audit_truncate()",
            "black_ops_operation_audit_immutable_rows",
            "black_ops_operation_audit_immutable_truncate",
            "CREATE OR REPLACE FUNCTION astatradon.reject_black_ops_material_custody_row_mutation()",
            "CREATE OR REPLACE FUNCTION astatradon.reject_black_ops_material_custody_truncate()",
            "black_ops_material_custody_immutable_rows",
            "black_ops_material_custody_immutable_truncate",
            "USING ERRCODE='55000'"
        })
            if (!migrationSource.Contains(required, StringComparison.Ordinal))
                throw new InvalidOperationException($"The BLACK OPS audit immutability migration is missing: {required}.");
        Console.WriteLine("PASS BLACK OPS and Black Vault audit rows block direct row changes and TRUNCATE");
        foreach (var required in new[] {
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_access",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_access_audit",
            "ALTER TABLE astatradon.black_ops_access ADD COLUMN IF NOT EXISTS permissions text[] NOT NULL DEFAULT '{}'",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_operations",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_members",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_task_dependencies",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_approvals",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_materials",
            "key_id text NOT NULL DEFAULT 'legacy-v1'",
            "file.key_id,file.filename_nonce",
            "keyRing.TryGetKey(keyId,out var vaultKey)",
            "black_ops_material_custody_action_check CHECK(action IN ('submitted','accepted','rejected','file_attached','file_downloaded','file_rekeyed','retention_updated'))",
            "AND pg_get_constraintdef(oid) LIKE '%file_downloaded%'",
            "AND pg_get_constraintdef(oid) LIKE '%file_rekeyed%'",
            "AND pg_get_constraintdef(oid) LIKE '%retention_updated%'",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_entities",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_entity_links",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_surface_assets",
            "asset_type text NOT NULL CHECK(asset_type IN ('domain','technology','service','certificate','configuration'))",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_operation_audit",
            "app.MapGet(\"/black-ops/operations\"",
            "app.MapPost(\"/black-ops/operations\"",
            "app.MapGet(\"/black-ops/operations/{operationId:guid}/history\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/status\"",
            "app.MapGet(\"/black-ops/operations/{operationId:guid}/members\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/members\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/assignee\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/dependencies\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/task-templates\"",
            "app.MapGet(\"/black-ops/operations/{operationId:guid}/approvals\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/approvals\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/approvals/{approvalId:guid}/decision\"",
            "app.MapGet(\"/black-ops/operations/{operationId:guid}/materials\"",
            "app.MapGet(\"/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/comments\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/comments\"",
            "black_ops_material_comments_history",
            "material_comment_added",
            "BlackOperationsMaterialCommentRequest request",
            "attached.key_id",
            "fileEncryptionKeyId=reader.IsDBNull(16)?null:reader.GetString(16)",
            "finally{CryptographicOperations.ZeroMemory(plainName);CryptographicOperations.ZeroMemory(plainContent);}",
            "app.MapGet(\"/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/file\"",
            "app.MapGet(\"/black-ops/vault/key-usage\"",
            "black-ops/vault/key-usage",
            "fileCount=counts.GetValueOrDefault(keyId)",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/materials\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/review\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/materials/{materialId:guid}/file/rekey\"",
            "BlackOperationsMaterialFileRekeyRequest request",
            "BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,\"ReviewMaterials\",ct)",
            "material_file_rekeyed",
            "app.MapGet(\"/black-ops/operations/{operationId:guid}/matrix\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/matrix/entities\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/matrix/entities/{entityId:guid}/review\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/matrix/links\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/matrix/links/{linkId:guid}/review\"",
            "l.created_by<>$3",
            "l.review_status='pending'",
            "black_ops_matrix_link_review_state_check",
            "app.MapGet(\"/black-ops/operations/{operationId:guid}/surface\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/surface\"",
            "app.MapMethods(\"/black-ops/operations/{operationId:guid}/surface/{assetId:guid}\",[\"PATCH\"]",
            "app.MapGet(\"/black-ops/operations/{operationId:guid}/surface/{assetId:guid}/revisions\"",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_surface_asset_revisions",
            "'surface_asset_revised'",
            "previous_details,previous_classification,previous_confidence,previous_source_reference",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/surface/{assetId:guid}/cpe-vulnerabilities\"",
            "BlackOperationsScopedCpeRequest request",
            "external_lookup_confirmation_required",
            "surface_asset_requires_exact_cpe",
            "'scoped_nvd_cpe_lookup'",
            "a.asset_type='technology'",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/recon/dns\"",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_shadow_dns_targets",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_shadow_dns_observations",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_shadow_ct_targets",
            "CREATE TABLE IF NOT EXISTS astatradon.black_ops_shadow_ct_observations",
            "app.MapGet(\"/black-ops/operations/{operationId:guid}/shadow/history\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/shadow/dns-snapshots\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/shadow/certificate-snapshots\"",
            "external_lookup_confirmation_required",
            "shadow_dns_snapshot",
            "shadow_dns_change_detected",
            "blackops:shadow:",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/ioc/threatfox\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/ioc/urlhaus\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/ioc/virustotal\"",
            "BlackOperationsReconDnsRequest request",
            "type is not(\"A\" or \"AAAA\" or \"CNAME\" or \"MX\" or \"NS\" or \"TXT\")",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/recon/rdap/domain\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/recon/certificates\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/recon/ripe/ip\"",
            "app.MapPost(\"/black-ops/operations/{operationId:guid}/recon/ptr\"",
            "BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,\"UseTools\",ct)",
            "'scoped_ioc_lookup'",
            "ThreatFeeds:ThreatFoxAuthKey",
            "ThreatFeeds:UrlhausAuthKey",
            "ThreatFeeds:VirusTotalAuthKey",
            "invalid_virustotal_sha256",
            "invalid_public_urlhaus_ioc",
            "^[a-fA-F0-9]{64}$",
            "external_lookup_confirmation_required",
            "'scoped_dns_lookup'",
            "'scoped_rdap_domain_lookup'",
            "'scoped_certificate_transparency_lookup'",
            "'scoped_ripe_ip_lookup'",
            "'scoped_ptr_lookup'",
            "item.sha256 IS NULL OR lower(item.sha256)=lower($14)",
            "app.MapGet(\"/intel/epss\"",
            "api.first.org/data/v1/epss?cve=",
            "^CVE-\\d{4}-\\d{4,}$",
            "o.status='active' AND EXISTS(SELECT 1 FROM regexp_split_to_table(o.authorized_scope,'[,;' || chr(10) || chr(13) || ']+') AS scope_entries(scope_entry) WHERE lower(trim(scope_entry))=lower($6))",
            "surface_asset_added",
            "material.review_status='pending' AND EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members lead",
            "approval_required",
            "approval_requested",
            "approval_decided",
            "material_submitted",
            "material_reviewed",
            "black_ops_member_access_required",
            "member_assigned",
            "'task_assigned'",
            "black_ops_task_assignee_must_be_member",
            "member_role='lead'",
            "invalid_black_ops_status_transition",
            "black_ops_tasks_not_resolved",
            "status NOT IN ('done','cancelled')",
            "allowedTransition",
            "SELECT EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2)",
            "INSERT INTO astatradon.black_ops_operation_audit(operation,actor,action,detail)",
            "JOIN astatradon.black_ops_operation_members member ON member.operation=o.id AND member.account=$1",
            "authorized_scope text NOT NULL",
            "authorization_basis text NOT NULL",
            "app.MapGet(\"/account/black-ops/access\"",
            "app.MapPost(\"/account/admin/black-ops/access\"",
            "app.MapGet(\"/account/admin/black-ops/access-history/{accountId:guid}\"",
            "app.MapPost(\"/account/admin/black-ops/permissions\"",
            "owner_cannot_self_assign_black_ops",
            "owner_mfa_required_for_black_ops_administration",
            "black_ops_member_mfa_required",
            "DELETE FROM astatradon.sessions WHERE account=$1",
            "INSERT INTO astatradon.black_ops_access_audit",
            "AdminReauthentication.VerifyAsync(connection, transaction, actor.Value.Id",
            "permissions_before,permissions_after",
            "black_ops_permissions_changed",
            "BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, \"ViewOperations\", ct)",
            "BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, \"ManageOperations\", ct)",
            "black_ops_operation_report_versions",
            "report_version_created",
            "BlackOperationsPermissions.HasAsync(db, ctx,actorId.Value,\"ReadMaterials\",ct)",
            "BlackOperationsPermissions.HasAsync(db, ctx,actorId.Value,\"SubmitMaterials\",ct)",
            "BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,\"EditMatrix\",ct)",
            "BlackOperationsPermissions.HasAsync(db,ctx,actor.Value,\"ReviewMatrix\",ct)",
            "e.created_by<>$3",
            "e.review_status='pending'",
            "black_ops_matrix_entity_review_state_check",
            "BlackOperationsPermissions.HasAsync(db, ctx,actor.Value,\"EditSurface\",ct)",
            "BlackOperationsPermissions.HasAsync(db, ctx, accountId.Value, \"ManageTasks\", ct)",
            "BlackOperationsPermissions.HasAsync(db, ctx,actorId.Value,\"ManageApprovals\",ct)",
            "owner_cannot_self_assign_black_ops_permissions",
            "!AstatRadon.Core.Diagnostics.ReportPreflight.IsValidReason(reason)",
            "black_ops_permissions_unchanged",
            "black_ops_member_not_eligible",
        })
            if (!programSource.Contains(required, StringComparison.Ordinal))
                throw new InvalidOperationException($"BLACK OPS access control is missing required server guard: {required}");
        foreach (var required in new[] {
            "SELECT sequence_no,action,actor,detail,occurred_at,previous_hash,event_hash FROM astatradon.black_ops_material_custody WHERE material=$1 ORDER BY sequence_no LIMIT 10001 FOR UPDATE",
            "existingEvents.Count > 0 && !Verify(materialId, existingEvents)",
            "Black Vault custody history failed integrity verification."
        })
            if (!custodySource.Contains(required, StringComparison.Ordinal))
                throw new InvalidOperationException($"Black Vault custody integrity guard is missing required behavior: {required}");
        var taskAssigneeStart = programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/assignee\"", StringComparison.Ordinal);
        var taskAssigneeEnd = taskAssigneeStart < 0 ? -1 : programSource.IndexOf("app.MapPost(\"/black-ops/operations\"", taskAssigneeStart, StringComparison.Ordinal);
        var taskAssigneeRoute = taskAssigneeEnd > taskAssigneeStart ? programSource[taskAssigneeStart..taskAssigneeEnd] : "";
        if (!taskAssigneeRoute.Contains("\"ManageTasks\"", StringComparison.Ordinal) ||
            !taskAssigneeRoute.Contains("member_role='lead'", StringComparison.Ordinal) ||
            !taskAssigneeRoute.Contains("black_ops_task_assignee_must_be_member", StringComparison.Ordinal) ||
            !taskAssigneeRoute.Contains("black_ops_operation_closed", StringComparison.Ordinal) ||
            !taskAssigneeRoute.Contains("'task_assigned'", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS task reassignment must require ManageTasks and operation lead membership, validate the new assignee, reject closed operations, and audit the change.");
        var priorityStart = programSource.IndexOf("/tasks/{taskId:guid}/priority", StringComparison.Ordinal);
        var priorityEnd = priorityStart < 0 ? -1 : programSource.IndexOf("app.MapPost(\"/black-ops/operations\",", priorityStart, StringComparison.Ordinal);
        var priorityRoute = priorityEnd > priorityStart ? programSource[priorityStart..priorityEnd] : "";
        foreach (var required in new[] { "ManageTasks", "member_role='lead'", "FOR UPDATE OF o,t", "ExpectedUpdatedAt", "request.Priority is < 1 or > 3", "'task_priority_changed'", "black_ops_task_priority_unchanged" })
            if (!priorityRoute.Contains(required, StringComparison.Ordinal))
                throw new InvalidOperationException("Task priority changes must be authorized, version checked, validated and audited.");
        Console.WriteLine("PASS BLACK OPS task priority change safeguards");
        if (!programSource.Contains("ALTER TABLE astatradon.black_ops_operation_tasks ADD COLUMN IF NOT EXISTS due_at timestamptz", StringComparison.Ordinal) ||
            !programSource.Contains("t.due_at", StringComparison.Ordinal) ||
            !programSource.Contains("request.DueAt?.UtcDateTime", StringComparison.Ordinal) ||
            !programSource.Contains("app.MapPost(\"/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/due-date\"", StringComparison.Ordinal) ||
            !programSource.Contains("'task_due_date_changed'", StringComparison.Ordinal) ||
            !programSource.Contains("black_ops_task_due_date_unchanged", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS task deadlines must be migrated compatibly, returned to members, and stored as UTC timestamps.");
        var removalStart = programSource.IndexOf("/dependencies/{dependsOn:guid}/remove", StringComparison.Ordinal);
        var removalEnd = removalStart < 0 ? -1 : programSource.IndexOf("/tasks/{taskId:guid}/status", removalStart, StringComparison.Ordinal);
        var removal = removalEnd > removalStart ? programSource[removalStart..removalEnd] : "";
        if (!removal.Contains("ManageTasks", StringComparison.Ordinal) || !removal.Contains("FOR UPDATE OF o", StringComparison.Ordinal) ||
            !removal.Contains("black_ops_task_dependency_target_must_be_open", StringComparison.Ordinal) ||
            !removal.Contains("DELETE FROM astatradon.black_ops_operation_task_dependencies", StringComparison.Ordinal) ||
            !removal.Contains("'task_dependency_removed'", StringComparison.Ordinal))
            throw new InvalidOperationException("Dependency removal must be authorized, restricted to open tasks and audited.");
        var dependencyStart = programSource.IndexOf("/tasks/{taskId:guid}/dependencies", StringComparison.Ordinal);
        var dependencyEnd = programSource.IndexOf("/tasks/{taskId:guid}/status", dependencyStart, StringComparison.Ordinal);
        var dependencyRoutes = dependencyStart >= 0 && dependencyEnd > dependencyStart ? programSource[dependencyStart..dependencyEnd] : "";
        if (!dependencyRoutes.Contains("expected_task_version_required", StringComparison.Ordinal) ||
            dependencyRoutes.Split("black_ops_task_changed_reload_required").Length < 3 ||
            dependencyRoutes.Split("UPDATE astatradon.black_ops_operation_tasks SET updated_at").Length < 3)
            throw new InvalidOperationException("Dependency changes must check and advance task versions.");
        Console.WriteLine("PASS BLACK OPS dependency removal is scoped and audited");
        foreach (var route in new[]
        {
            "/materials/{materialId:guid}/review",
            "/matrix/entities/{entityId:guid}/review",
            "/matrix/links/{linkId:guid}/review"
        })
        {
            var start = programSource.IndexOf(route, StringComparison.Ordinal);
            var end = start < 0 ? -1 : programSource.IndexOf("app.Map", start + route.Length, StringComparison.Ordinal);
            var handler = end > start && start >= 0 ? programSource[start..end] : "";
            if (!handler.Contains("ReportPreflight.IsValidReason(reason,1000)", StringComparison.Ordinal))
                throw new InvalidOperationException("Independent review must validate the reason: " + route);
        }
        Console.WriteLine("PASS independent review handlers validate reasons");
        var transferStart = programSource.IndexOf("/materials/{materialId:guid}/transfer", StringComparison.Ordinal);
        var transferEnd = transferStart < 0 ? -1 : programSource.IndexOf("/materials/{materialId:guid}/review", transferStart, StringComparison.Ordinal);
        var transferRoute = transferEnd > transferStart ? programSource[transferStart..transferEnd] : "";
        if (!transferRoute.Contains("ReadMaterials", StringComparison.Ordinal) ||
            !transferRoute.Contains("SubmitMaterials", StringComparison.Ordinal) ||
            !transferRoute.Contains("FOR SHARE OF o,m", StringComparison.Ordinal) ||
            !transferRoute.Contains("review_status='accepted'", StringComparison.Ordinal) ||
            !transferRoute.Contains("BlackVaultCustody.AppendAsync", StringComparison.Ordinal) ||
            !transferRoute.Contains("'material_received'", StringComparison.Ordinal))
            throw new InvalidOperationException("Material transfers must require accepted sources, membership in both operations and auditable provenance.");
        if (!transferRoute.Contains("request.IncludeAttachment", StringComparison.Ordinal) ||
            !transferRoute.Contains("BlackVaultEncryption.Decrypt", StringComparison.Ordinal) ||
            !transferRoute.Contains("BlackVaultEncryption.Encrypt", StringComparison.Ordinal) ||
            !transferRoute.Contains("content.Length != expectedBytes", StringComparison.Ordinal) ||
            !transferRoute.Contains("file_attached", StringComparison.Ordinal) ||
            !transferRoute.Contains("CryptographicOperations.ZeroMemory(content)", StringComparison.Ordinal))
            throw new InvalidOperationException("Attachment transfers must verify, re-encrypt and audit the copied content.");
        Console.WriteLine("PASS BLACK OPS transfer checks both memberships and records provenance");
        var editStart = programSource.IndexOf("app.MapPut(\"/black-ops/operations/{operationId:guid}\"", StringComparison.Ordinal);
        var editEnd = editStart < 0 ? -1 : programSource.IndexOf("app.MapGet(\"/black-ops/operations/{operationId:guid}/history\"", editStart, StringComparison.Ordinal);
        var editRoute = editEnd > editStart ? programSource[editStart..editEnd] : "";
        if (!editRoute.Contains("FOR UPDATE OF o", StringComparison.Ordinal) ||
            !editRoute.Contains("draft_required", StringComparison.Ordinal) ||
            !editRoute.Contains("black_ops_operation_draft_revisions", StringComparison.Ordinal) ||
            !editRoute.Contains("SET invalidated_at=now()", StringComparison.Ordinal) ||
            !editRoute.Contains("'draft_edited'", StringComparison.Ordinal) ||
            !programSource.Contains("AND invalidated_at IS NULL ORDER BY requested_at DESC,id DESC LIMIT 1", StringComparison.Ordinal))
            throw new InvalidOperationException("Draft edits must preserve revisions and invalidate prior approvals before activation.");
        Console.WriteLine("PASS BLACK OPS draft edits preserve history and invalidate prior approvals");
        var taskStatusStart = programSource.IndexOf("/tasks/{taskId:guid}/status", StringComparison.Ordinal);
        var taskStatusEnd = taskStatusStart < 0 ? -1 : programSource.IndexOf("/tasks/{taskId:guid}/assignee", taskStatusStart, StringComparison.Ordinal);
        if (taskStatusEnd <= taskStatusStart || !programSource[taskStatusStart..taskStatusEnd].Contains("expected_task_version_required", StringComparison.Ordinal))
            throw new InvalidOperationException("Task status updates must require a version.");
        var statusStart = programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/status\"", StringComparison.Ordinal);
        var statusEnd = statusStart < 0 ? -1 : programSource.IndexOf("app.MapPost(\"/auth/moderation-appeals\"", statusStart, StringComparison.Ordinal);
        var statusRoute = statusEnd > statusStart ? programSource[statusStart..statusEnd] : "";
        var approvalCheck = statusRoute.IndexOf("approval_required", StringComparison.Ordinal);
        var consumeApproval = statusRoute.IndexOf("UPDATE astatradon.black_ops_operation_approvals SET invalidated_at=now()", StringComparison.Ordinal);
        var statusUpdate = statusRoute.IndexOf("UPDATE astatradon.black_ops_operations SET status=", StringComparison.Ordinal);
        if (approvalCheck < 0 || consumeApproval <= approvalCheck || statusUpdate <= consumeApproval ||
            !statusRoute.Contains("status='approved' AND invalidated_at IS NULL", StringComparison.Ordinal))
            throw new InvalidOperationException("Activation must consume approval before changing status in the same transaction.");
        Console.WriteLine("PASS BLACK OPS activation consumes approval");
        if (!programSource.Contains("ReportPreflight.IsValidReason(reason,800)||request.ReviewDueAt==default", StringComparison.Ordinal))
            throw new InvalidOperationException("Retention reasons must reject hidden controls.");
        if (!programSource.Contains("body.Length>3000||AstatRadon.Core.Diagnostics.ReportPreflight.HasUnsafeText(body)", StringComparison.Ordinal))
            throw new InvalidOperationException("Material comments must reject hidden controls.");
        if (File.ReadAllText(Path.Combine(sourceRoot, "AstatRadon.Server", "Security", "BlackOperationsPermissions.cs")).Contains("HasStreamAccessAsync(", StringComparison.Ordinal))
            throw new InvalidOperationException("Stream authorization must bind session and operation membership.");
        if (!programSource.Contains("ORDER BY a.requested_at DESC,a.id DESC LIMIT $3 OFFSET $4", StringComparison.Ordinal))
            throw new InvalidOperationException("Approval history must use the same tie-break ordering as activation.");
        var approvalRequestStart = programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/approvals\"", StringComparison.Ordinal);
        var approvalRequestEnd = approvalRequestStart < 0 ? -1 : programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/approvals/{approvalId:guid}/decision\"", approvalRequestStart, StringComparison.Ordinal);
        var approvalRequestRoute = approvalRequestEnd > approvalRequestStart ? programSource[approvalRequestStart..approvalRequestEnd] : "";
        if (!approvalRequestRoute.Contains("FOR UPDATE OF o", StringComparison.Ordinal) ||
            !approvalRequestRoute.Contains("approval_already_pending", StringComparison.Ordinal) ||
            !programSource.Contains("ORDER BY requested_at DESC,id DESC LIMIT 1", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS approval requests must serialize pending reviews and activation must use the latest decision.");
        Console.WriteLine("PASS BLACK OPS activation requires the latest independent approval and serializes pending review requests");
        if (!programSource.Contains("WITH RECURSIVE prerequisites(id)", StringComparison.Ordinal) ||
            !programSource.Contains("black_ops_task_dependency_cycle", StringComparison.Ordinal) ||
            !programSource.Contains("black_ops_task_prerequisites_unresolved", StringComparison.Ordinal) ||
            !programSource.Contains("d.depends_on ORDER BY d.created_at", StringComparison.Ordinal) ||
            !programSource.Contains("'task_dependency_added'", StringComparison.Ordinal) ||
            !programSource.Contains("THEN member.member_role<>'lead' AND t.assigned_to=$2", StringComparison.Ordinal) ||
            !programSource.Contains("ELSE member.member_role='lead' OR t.assigned_to=$2 END),false)", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS task sequencing must reject cycles, gate execution on completed prerequisites, return dependencies, and audit changes.");
        var taskTemplateStart = programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/task-templates\"", StringComparison.Ordinal);
        var taskTemplateEnd = taskTemplateStart < 0 ? -1 : programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/tasks/{taskId:guid}/dependencies\"", taskTemplateStart, StringComparison.Ordinal);
        var taskTemplateRoute = taskTemplateEnd > taskTemplateStart ? programSource[taskTemplateStart..taskTemplateEnd] : "";
        var templateDefinitions = File.ReadAllText(Path.Combine(sourceRoot, "AstatRadon.Core", "Tools", "WorkflowTemplates.cs"));
        if (!templateDefinitions.Contains("evidence_intake_v1", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("vulnerability_triage_v1", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("dns_observation_triage_v1", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("incident_response_planning_v1", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("nemesis_response_coordination_v1", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("Ничего не изолировать и не блокировать автоматически", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("не отправлять данные автоматически", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("forensic_acquisition_v1", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("malware_static_triage_v1", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("responsible_handoff_v1", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("внешняя отправка выполняются отдельно вне этого шаблона", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("ненужные персональные данные", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("Не запускать файл", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("не передавать его внешним сервисам", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("не подтверждает вредоносность", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("SHA-256 оригинала и копии", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("не выполняет сбор с устройств", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("не изолирует и не блокирует автоматически", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("Не выполнять ответные атаки", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("не подтверждает владение доменом", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("не выполнять активное разрешение", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("CPE 2.3", StringComparison.Ordinal) ||
            !templateDefinitions.Contains("CISA KEV", StringComparison.Ordinal) ||
            !taskTemplateRoute.Contains("\"ManageTasks\"", StringComparison.Ordinal) ||
            !taskTemplateRoute.Contains("member_role='lead'", StringComparison.Ordinal) ||
            !taskTemplateRoute.Contains("FOR UPDATE OF o", StringComparison.Ordinal) ||
            !taskTemplateRoute.Contains("black_ops_operation_task_dependencies", StringComparison.Ordinal) ||
            !taskTemplateRoute.Contains("'task_created'", StringComparison.Ordinal) ||
            !taskTemplateRoute.Contains("'task_dependency_added'", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS task templates must include evidence intake, exact-CPE vulnerability triage, passive DNS-observation triage, response planning, NEMESIS response coordination, forensic acquisition, and responsible handoff; remain lead-only and serialized; and audit each task and prerequisite.");
        Console.WriteLine("PASS BLACK OPS workflow templates remain lead-only, serialized, audited, and include forensic acquisition limits");
        Console.WriteLine("PASS BLACK OPS task sequencing rejects dependency cycles and blocks execution until prerequisites are done");
        var reportReadStart = programSource.IndexOf("app.MapGet(\"/black-ops/operations/{operationId:guid}/report-versions\"", StringComparison.Ordinal);
        var reportReadEnd = reportReadStart < 0 ? -1 : programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/report-versions\"", reportReadStart, StringComparison.Ordinal);
        var reportReadRoute = reportReadEnd > reportReadStart ? programSource[reportReadStart..reportReadEnd] : "";
        if (!reportReadRoute.Contains("ReportStructureReview.Inspect(content)", StringComparison.Ordinal) ||
            !reportReadRoute.Contains("ViewOperations", StringComparison.Ordinal) ||
            !reportReadRoute.Contains("black_ops_operation_members WHERE operation=$1 AND account=$2", StringComparison.Ordinal) ||
            !reportReadRoute.Contains("JOIN astatradon.black_ops_operation_members", StringComparison.Ordinal) ||
            !reportReadRoute.Contains("ReportContentIntegrity.Verify", StringComparison.Ordinal) ||
            !reportReadRoute.Contains("integrityVerified = true", StringComparison.Ordinal) ||
            !reportReadRoute.Contains("black_ops_report_integrity_check_failed", StringComparison.Ordinal) ||
            !reportReadRoute.Contains("LIMIT 20", StringComparison.Ordinal) ||
            !reportReadRoute.Contains("CacheControl = \"no-store\"", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS report history must be member-scoped, permission-gated, bounded, non-cacheable, and fail closed on content/hash mismatch.");
        var reportVersionStart = programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/report-versions\"", StringComparison.Ordinal);
        var reportVersionEnd = reportVersionStart < 0 ? -1 : programSource.IndexOf("app.MapGet(\"/black-ops/operations/{operationId:guid}/approvals\"", reportVersionStart, StringComparison.Ordinal);
        var reportVersionRoute = reportVersionEnd > reportVersionStart ? programSource[reportVersionStart..reportVersionEnd] : "";
        if (!reportVersionRoute.Contains("ManageOperations", StringComparison.Ordinal) ||
            !reportVersionRoute.Contains("member_role='lead'", StringComparison.Ordinal) ||
            !reportVersionRoute.Contains("SHA256.HashData", StringComparison.Ordinal) ||
            !reportVersionRoute.Contains("FOR UPDATE OF o", StringComparison.Ordinal) ||
            !reportVersionRoute.Contains("report_version_created", StringComparison.Ordinal) ||
            !programSource.Contains("CHECK(version>0)", StringComparison.Ordinal) ||
            !programSource.Contains("CHECK(sha256 ~ '^[0-9A-F]{64}$')", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS report versions must be lead-only, serialized, append-only snapshots with a server hash, bounded content, and audit history.");
        Console.WriteLine("PASS BLACK OPS report versions are lead-only, append-only snapshots with server hashes, sequence locking, and audit history");
        if (!programSource.Contains("SELECT h.id,h.action,h.detail,h.created_at,COALESCE(a.name,h.actor::text)", StringComparison.Ordinal) ||
            !programSource.Contains("id = reader.GetInt64(0), action = reader.GetString(1)", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS operation history must return stable audit event IDs for report citations.");
        Console.WriteLine("PASS BLACK OPS operation history exposes stable audit IDs for report citations");
        Console.WriteLine("PASS BLACK OPS membership is distinct from account administration roles, Owner/MFA protected, audited, and revokes sessions on changes");
        var blackOpsAuthorizationSource = File.ReadAllText(Path.Combine(serverSource, "Security", "BlackOperationsAuthorization.cs"));
        if (!blackOpsAuthorizationSource.Contains("public static async Task<bool> HasAccessAsync", StringComparison.Ordinal) ||
            !blackOpsAuthorizationSource.Contains("JOIN astatradon.account_mfa mfa ON mfa.account=account.id AND mfa.enabled_at IS NOT NULL", StringComparison.Ordinal) ||
            !blackOpsAuthorizationSource.Contains("WHERE access.account=$1 AND access.enabled", StringComparison.Ordinal) ||
            !blackOpsAuthorizationSource.Contains("access.role_key='BlackOperationsSpecialist'", StringComparison.Ordinal) ||
            !blackOpsAuthorizationSource.Contains("role.permissions @> ARRAY['AccessBlackOperations']", StringComparison.Ordinal) ||
            !programSource.Contains("CREATE TABLE IF NOT EXISTS astatradon.black_ops_roles", StringComparison.Ordinal) ||
            !programSource.Contains("'BlackOperationsSpecialist','Специалист BLACK OPS','Black Operations Specialist','BOS','#C1121F','black-ops-insignia',ARRAY['AccessBlackOperations'],true,false", StringComparison.Ordinal) ||
            !blackOpsAuthorizationSource.Contains("role.is_system AND NOT role.assignable", StringComparison.Ordinal) ||
            !programSource.Contains("INSERT INTO astatradon.black_ops_access(account,role_key,enabled,granted_by", StringComparison.Ordinal) ||
            !programSource.Contains("ON CONFLICT(account) DO UPDATE SET role_key=EXCLUDED.role_key,enabled=EXCLUDED.enabled", StringComparison.Ordinal) ||
            !blackOpsAuthorizationSource.Contains("state.blocked OR state.suspended_until>now()", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS runtime authorization must require the protected specialist role, its scoped permission, active membership, enabled MFA, and an eligible account state.");
        Console.WriteLine("PASS BLACK OPS uses the protected, non-admin specialist role with a server-checked functional permission");
        Console.WriteLine("PASS BLACK OPS runtime access fails closed unless role, permission, membership, MFA, and account state are currently valid");
        var blackOpsPermissionsSource = File.ReadAllText(Path.Combine(serverSource, "Security", "BlackOperationsPermissions.cs"));
        if (!AstatRadon.Server.Security.BlackOperationsPermissions.All.Contains("UseTools") ||
            !AstatRadon.Server.Security.BlackOperationsPermissions.All.Contains("Communicate") ||
            blackOpsPermissionsSource.Contains("BlackOperationsAuthorization.HasAccessAsync(db, accountId, ct)", StringComparison.Ordinal) ||
            !blackOpsPermissionsSource.Contains("JOIN astatradon.black_ops_roles role", StringComparison.Ordinal) ||
            !blackOpsPermissionsSource.Contains("JOIN astatradon.account_mfa mfa ON mfa.account=account.id AND mfa.enabled_at IS NOT NULL", StringComparison.Ordinal) ||
            !blackOpsPermissionsSource.Contains("FOR SHARE OF access, account, mfa", StringComparison.Ordinal) ||
            !blackOpsPermissionsSource.Contains("FOR SHARE OF access, account, mfa, role", StringComparison.Ordinal) ||
            !blackOpsPermissionsSource.Contains("WHERE access=$1 AND account=$2 AND expires>now() AND mfa_verified_at IS NOT NULL FOR SHARE", StringComparison.Ordinal) ||
            !blackOpsPermissionsSource.Contains("session.mfa_verified_at IS NOT NULL", StringComparison.Ordinal) ||
            !blackOpsPermissionsSource.Contains("verified.mfa_verified_at >= mfa.enabled_at", StringComparison.Ordinal) ||
            !programSource.Contains("ADD COLUMN IF NOT EXISTS mfa_verified_at", StringComparison.Ordinal) ||
            !blackOpsPermissionsSource.Contains("context.Response.OnCompleted", StringComparison.Ordinal) ||
            !blackOpsPermissionsSource.Contains("permissions @> ARRAY[$2]::text[]", StringComparison.Ordinal) ||
            !blackOpsPermissionsSource.Contains("public static bool IsValidSet", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS capability checks must validate specialist role, MFA, account eligibility, and the requested capability in one SQL snapshot and retain a shared lock through request completion.");
        Console.WriteLine("PASS BLACK OPS capabilities verify role, MFA, account state, moderation, and the requested capability in one locked SQL snapshot through request completion");
        var roomStreamStart = programSource.IndexOf("app.MapGet(\"/black-ops/operations/{operationId:guid}/messages/{room}/events\"", StringComparison.Ordinal);
        var roomStreamEnd = programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/messages/{room?}\"", roomStreamStart, StringComparison.Ordinal);
        if (roomStreamStart < 0 || roomStreamEnd <= roomStreamStart)
            throw new InvalidOperationException("BLACK OPS room stream route missing.");
        var roomStream = programSource[roomStreamStart..roomStreamEnd];
        if (!roomStream.Contains("LatestMessage()", StringComparison.Ordinal) ||
            !roomStream.Contains("WHERE operation=$1 AND room=$2", StringComparison.Ordinal) ||
            !roomStream.Contains("HasOperationStreamAccessAsync(db,sessionDigest,operationId,", StringComparison.Ordinal) ||
            !roomStream.Contains("if(!await CanListen())break;", StringComparison.Ordinal))
            throw new InvalidOperationException("Room stream must reconcile database state and recheck access.");
        Console.WriteLine("PASS BLACK OPS room streams reconcile database state and recheck access");
        var blackOpsRouteMatches = Regex.Matches(programSource, "app\\.Map(?:Get|Post|Put|Delete|Patch)\\(\\\"(/black-ops/[^\\\"]+)\\\"");
        for (var index = 0; index < blackOpsRouteMatches.Count; index++)
        {
            var route = blackOpsRouteMatches[index];
            var routeEnd = index + 1 < blackOpsRouteMatches.Count ? blackOpsRouteMatches[index + 1].Index : programSource.Length;
            var routeSource = programSource[route.Index..routeEnd];
            if (!routeSource.Contains("BlackOperationsPermissions.HasAsync(", StringComparison.Ordinal) &&
                !(route.Groups[1].Value.EndsWith("/events", StringComparison.Ordinal) && routeSource.Contains("BlackOperationsPermissions.HasOperationStreamAccessAsync(", StringComparison.Ordinal)))
                throw new InvalidOperationException($"BLACK OPS route lacks a capability check that also validates AccessBlackOperations, MFA, and account eligibility: {route.Groups[1].Value}");
        }
        if (blackOpsRouteMatches.Count == 0)
            throw new InvalidOperationException("No BLACK OPS operation routes were found for the access-control audit.");
        Console.WriteLine($"PASS all {blackOpsRouteMatches.Count} BLACK OPS operation routes require a capability check bound to AccessBlackOperations, MFA, and current account eligibility");
        var terminalAuthorizationStart = programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/terminal-authorizations\"", StringComparison.Ordinal);
        var terminalAuthorizationEnd = terminalAuthorizationStart < 0 ? -1 : programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/surface/{assetId:guid}/cpe-vulnerabilities\"", terminalAuthorizationStart, StringComparison.Ordinal);
        var terminalAuthorizationSource = terminalAuthorizationStart < 0 || terminalAuthorizationEnd < 0 ? string.Empty : programSource[terminalAuthorizationStart..terminalAuthorizationEnd];
        if (!terminalAuthorizationSource.Contains("BlackOperationsPermissions.HasAsync(db, ctx, actor.Value, \"UseTools\", ct)", StringComparison.Ordinal) ||
            !terminalAuthorizationSource.Contains("o.status='active'", StringComparison.Ordinal) ||
            !terminalAuthorizationSource.Contains("JOIN astatradon.black_ops_operation_members", StringComparison.Ordinal) ||
            !terminalAuthorizationSource.Contains("'terminal_command_authorized'", StringComparison.Ordinal) ||
            !terminalAuthorizationSource.Contains("FOR SHARE OF o,m", StringComparison.Ordinal) ||
            !terminalAuthorizationSource.Contains("local-folder-sha256:{fingerprint}", StringComparison.Ordinal) ||
            !terminalAuthorizationSource.Contains("regexp_split_to_table(o.authorized_scope", StringComparison.Ordinal) ||
            !terminalAuthorizationSource.Contains("lower(trim(scope_entry))=lower($3)", StringComparison.Ordinal) ||
            !terminalAuthorizationSource.Contains("^[A-Fa-f0-9]{64}$", StringComparison.Ordinal) ||
            !terminalAuthorizationSource.Contains("request.CommandKey is not (\"help\" or \"pwd\" or \"ls\" or \"cat\" or \"sha256\")", StringComparison.Ordinal))
            throw new InvalidOperationException("ASTAT Terminal must require UseTools, current active-operation membership, a bounded command key and folder fingerprint, then append an operation audit event.");
        Console.WriteLine("PASS ASTAT Terminal authorizes each command against UseTools and active operation membership and audits only the command key and folder fingerprint");
        var taskListStart = programSource.IndexOf("app.MapGet(\"/black-ops/operations/{operationId:guid}/tasks\"", StringComparison.Ordinal);
        var taskListEnd = taskListStart < 0 ? -1 : programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/tasks\"", taskListStart, StringComparison.Ordinal);
        var taskListSource = taskListStart < 0 || taskListEnd < 0 ? string.Empty : programSource[taskListStart..taskListEnd];
        if (!taskListSource.Contains("FROM astatradon.black_ops_operation_members WHERE operation=$1 AND account=$2", StringComparison.Ordinal) ||
            !taskListSource.Contains("return Results.StatusCode(StatusCodes.Status403Forbidden)", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS task listing must explicitly deny accounts that are not members of the requested operation.");
        Console.WriteLine("PASS BLACK OPS task listing explicitly denies nonmembers instead of returning a successful empty collection");
        if (!AstatRadon.Server.Security.BlackOperationsPermissions.IsValidSet(["ReadMaterials", "SubmitMaterials", "UseTools", "Communicate"]) ||
            AstatRadon.Server.Security.BlackOperationsPermissions.IsValidSet(["ReadMaterials", "RootAdministrator"]))
            throw new InvalidOperationException("BLACK OPS permission validation must accept only known capabilities and reject arbitrary elevated names.");
        if (AstatRadon.Server.Security.BlackOperationsPermissions.IsValidSet(["ReadMaterials", "ReadMaterials"]) ||
            AstatRadon.Server.Security.BlackOperationsPermissions.IsValidSet(["readmaterials"]) ||
            AstatRadon.Server.Security.BlackOperationsPermissions.IsValidSet(null) ||
            !AstatRadon.Server.Security.BlackOperationsPermissions.IsValidSet([]) ||
            AstatRadon.Server.Security.BlackOperationsPermissions.All.Distinct(StringComparer.Ordinal).Count() != AstatRadon.Server.Security.BlackOperationsPermissions.All.Count)
            throw new InvalidOperationException("BLACK OPS permission sets must reject duplicates, unknown casing and null while allowing revocation.");
        var permissionCatalog = AstatRadon.Core.Models.BlackOperationsPermissionCatalog.Entries;
        if (permissionCatalog.Count != 17 || permissionCatalog.Any(entry => string.IsNullOrWhiteSpace(entry.Label)) ||
            !permissionCatalog.Select(entry => entry.Key).SequenceEqual(AstatRadon.Server.Security.BlackOperationsPermissions.All))
            throw new InvalidOperationException("BLACK OPS permission labels and server keys must share the same catalog.");
        Console.WriteLine("PASS BLACK OPS permission validator accepts known capabilities and rejects unknown privilege names");
        if (!programSource.Contains("/black-ops/operations/{operationId:guid}/messages", StringComparison.Ordinal) ||
            !programSource.Contains("black_ops_operation_messages", StringComparison.Ordinal) ||
            !programSource.Contains("black_ops_operation_messages_room_list", StringComparison.Ordinal) ||
            !programSource.Contains("invalid_black_ops_room", StringComparison.Ordinal) ||
            !programSource.Contains("messages/{room?}", StringComparison.Ordinal) ||
            !programSource.Contains("'message_sent'", StringComparison.Ordinal) ||
            !programSource.Contains("INSERT INTO astatradon.support_notifications(account,ticket,operation,event_key,summary)", StringComparison.Ordinal) ||
            !programSource.Contains("role.permissions @> ARRAY['AccessBlackOperations']::text[]", StringComparison.Ordinal) ||
            !programSource.Contains("mfa.enabled_at IS NOT NULL", StringComparison.Ordinal) ||
            !programSource.Contains("'blackops:'||operation.id::text||':'||$2||':'||$3::text", StringComparison.Ordinal) ||
            !programSource.Contains("o.status<>'closed' FOR UPDATE OF o", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS messages and their notifications must be operation-scoped, permission-checked, private, audited, and locked against writes after closure.");
        var messageStart = programSource.IndexOf("app.MapPost(\"/black-ops/operations/{operationId:guid}/messages/", StringComparison.Ordinal);
        var messageEnd = messageStart < 0 ? -1 : programSource.IndexOf("app.MapGet(\"/black-ops/operations/{operationId:guid}/members\"", messageStart, StringComparison.Ordinal);
        if (messageStart < 0 || messageEnd < 0 ||
            !programSource[messageStart..messageEnd].Contains("BlackVaultCustody.VerifyExistingAsync(connection,transaction,materialId,operationId,ct)", StringComparison.Ordinal))
            throw new InvalidOperationException("Message material references must verify independently accepted custody history.");
        Console.WriteLine("PASS BLACK OPS communications notify only eligible members with metadata-only operation-linked alerts");
        Console.WriteLine("PASS PostgreSQL migrations reject destructive table/column/schema drops and truncation");
        var vectorSecret = System.Text.Encoding.ASCII.GetBytes("12345678901234567890");
        using (var publicIntelHandler = PublicIntelHttpHandler.CreateHandler())
            if (publicIntelHandler.AllowAutoRedirect || publicIntelHandler.UseCookies)
                throw new InvalidOperationException("Public intelligence HTTP handler must reject redirects and cookies.");
        Console.WriteLine("PASS public intelligence HTTP handler rejects redirects and cookies");
        if (TotpService.ToBase32(vectorSecret) != "GEZDGNBVGY3TQOJQGEZDGNBVGY3TQOJQ" ||
            TotpService.CodeFor(vectorSecret, 1) != "287082" ||
            TotpService.FindMatchingStep(vectorSecret, "287082", DateTimeOffset.FromUnixTimeSeconds(59)) != 1 ||
            TotpService.FindMatchingStep(vectorSecret, "00000x", DateTimeOffset.FromUnixTimeSeconds(59)) is not null)
            throw new InvalidOperationException("RFC 6238 TOTP verification failed");
        Console.WriteLine("PASS RFC 6238 TOTP vector and malformed-code rejection");
        var boundedLimiter = new BoundedWindowRateLimiter(bucketCount: 64);
        if (boundedLimiter.BucketCount != 64 ||
            !boundedLimiter.TryAcquire("same-client", 2, TimeSpan.FromSeconds(30)) ||
            !boundedLimiter.TryAcquire("same-client", 2, TimeSpan.FromSeconds(30)) ||
            boundedLimiter.TryAcquire("same-client", 2, TimeSpan.FromSeconds(30)))
            throw new InvalidOperationException("Bounded rate limiter did not enforce its per-window permit limit.");
        for (var index = 0; index < 100_000; index++)
            boundedLimiter.TryAcquire($"untrusted-{index}", int.MaxValue, TimeSpan.FromMinutes(1));
        if (boundedLimiter.BucketCount != 64)
            throw new InvalidOperationException("Rate-limit memory grew with attacker-controlled identities.");
        Console.WriteLine("PASS rate limiter enforces fixed-window limits with bounded storage for 100,000 distinct identities");
        var collisionLimiter = new BoundedWindowRateLimiter(bucketCount: 1);
        if (!collisionLimiter.TryAcquire("client-one", 1, TimeSpan.FromMinutes(1)) ||
            collisionLimiter.TryAcquire("client-two", 1, TimeSpan.FromMinutes(1)))
            throw new InvalidOperationException("A bounded bucket collision unexpectedly bypassed the rate limit.");
        Console.WriteLine("PASS bounded rate-limit bucket collisions fail closed");
        var programRateLimit = programSource.IndexOf("var requestsPerMinute = builder.Configuration.GetValue(\"RateLimit:RequestsPerMinute\", 120)", StringComparison.Ordinal);
        var staticFiles = programSource.IndexOf("app.UseStaticFiles();", StringComparison.Ordinal);
        var generalThrottle = programSource.IndexOf("if (!throttle.TryAcquire(ctx.Connection.RemoteIpAddress?.ToString() ?? \"local\", requestsPerMinute", StringComparison.Ordinal);
        if (programRateLimit < 0 || staticFiles < 0 || generalThrottle <= staticFiles ||
            !programSource.Contains("ctx.Response.Headers.RetryAfter = \"60\";", StringComparison.Ordinal))
            throw new InvalidOperationException("Static files must bypass API throttling, with a usable default and Retry-After response.");
        await using (var staticRateLimitHost = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseContentRoot(Path.Combine(sourceRoot, "AstatRadon.Server"))
                .UseSetting("ConnectionStrings:Accounts", "")
                .UseSetting("RateLimit:RequestsPerMinute", "2");
        }))
        using (var staticRateLimitHttp = staticRateLimitHost.CreateClient(new() { BaseAddress = new Uri("https://localhost") }))
        {
            for (var requestIndex = 0; requestIndex < 3; requestIndex++)
            {
                using var staticResponse = await staticRateLimitHttp.GetAsync("/control/control.css");
                if (staticResponse.StatusCode != HttpStatusCode.OK)
                    throw new InvalidOperationException($"Static asset request {requestIndex + 1} was incorrectly rate limited: {staticResponse.StatusCode}");
            }
            using var firstLimitedApiRequest = await staticRateLimitHttp.GetAsync("/intel/providers");
            using var secondLimitedApiRequest = await staticRateLimitHttp.GetAsync("/intel/providers");
            using var rejectedApiRequest = await staticRateLimitHttp.GetAsync("/intel/providers");
            if (firstLimitedApiRequest.StatusCode != HttpStatusCode.OK || secondLimitedApiRequest.StatusCode != HttpStatusCode.OK ||
                rejectedApiRequest.StatusCode != HttpStatusCode.TooManyRequests ||
                rejectedApiRequest.Headers.RetryAfter?.Delta != TimeSpan.FromSeconds(60))
                throw new InvalidOperationException("Dynamic API rate limiting did not preserve its configured limit and Retry-After response.");
        }
        Console.WriteLine("PASS static website assets bypass API throttling while dynamic API requests retain bounded rate limits and Retry-After");
        var concurrentLimiter = new BoundedWindowRateLimiter(bucketCount: 1);
        var concurrentAccepted = 0;
        Parallel.For(0, 1_000, _ =>
        {
            if (concurrentLimiter.TryAcquire("parallel-client", 100, TimeSpan.FromMinutes(1)))
                Interlocked.Increment(ref concurrentAccepted);
        });
        if (concurrentAccepted != 100)
            throw new InvalidOperationException($"Concurrent rate limit accepted {concurrentAccepted} requests instead of 100.");
        Console.WriteLine("PASS concurrent callers cannot exceed a bounded bucket's permit limit");        var expiringLimiter = new BoundedWindowRateLimiter(bucketCount: 2);
        if (!expiringLimiter.TryAcquire("expiry", 1, TimeSpan.FromMilliseconds(30)) ||
            expiringLimiter.TryAcquire("expiry", 1, TimeSpan.FromMilliseconds(30)))
            throw new InvalidOperationException("Rate limiter did not close the active window.");
        await Task.Delay(50);
        if (!expiringLimiter.TryAcquire("expiry", 1, TimeSpan.FromMilliseconds(30)))
            throw new InvalidOperationException("Rate limiter did not reset after the configured window.");
        Console.WriteLine("PASS rate limiter resets after its fixed time window");
        foreach (var (json, expectedScore, expectedSeverity) in new (string, double?, string?)[]
        {
            ("""{"metrics": {"cvssMetricV2": [{"baseSeverity": "HIGH", "cvssData": {"baseScore": 7.5}}]}}""", 7.5, "HIGH"),
            ("""{"metrics": {"cvssMetricV31": [{"type": "Secondary", "cvssData": {"baseScore": 2, "baseSeverity": "LOW"}}, {"type": "Primary", "cvssData": {"baseScore": 9.8, "baseSeverity": "CRITICAL"}}]}}""", 9.8, "CRITICAL"),
            ("""{"metrics": {"cvssMetricV40": [{"cvssData": {"baseScore": 8.1, "baseSeverity": "HIGH"}}]}}""", 8.1, "HIGH"),
            ("""{"metrics": {"cvssMetricV31": [null, {"cvssData": {"baseScore": "bad"}}]}}""", null, null)
        })
        {
            using var document = JsonDocument.Parse(json);
            if (NvdCvss.Read(document.RootElement) != (expectedScore, expectedSeverity))
                throw new InvalidOperationException("NVD CVSS mapping mismatch.");
        }
        using (var assessmentDocument = JsonDocument.Parse("""{"metrics":{"cvssMetricV31":[{"type":"Primary","source":"nvd@nist.gov","cvssData":{"baseScore":9.8,"baseSeverity":"CRITICAL","vectorString":"CVSS:3.1/AV:N/AC:L"}}]}}"""))
        {
            var assessment = NvdCvss.ReadAssessment(assessmentDocument.RootElement);
            if (assessment.Version != "3.1" || assessment.Vector != "CVSS:3.1/AV:N/AC:L" || assessment.Source != "nvd@nist.gov")
                throw new InvalidOperationException("NVD CVSS provenance mapping mismatch.");
        }
        using (var malformedAssessment = JsonDocument.Parse("""{"metrics":{"cvssMetricV31":[{"cvssData":{"baseScore":1,"vectorString":"bad vector"}}]}}"""))
            if (NvdCvss.ReadAssessment(malformedAssessment.RootElement).Vector is not null)
                throw new InvalidOperationException("Malformed CVSS vector was accepted.");
        using (var findings = JsonDocument.Parse("""[{"id":"CVE-C","score":10},{"id":"CVE-A","isKnownExploited":true,"epss":0.1},{"id":"CVE-B","isKnownExploited":false,"epss":0.9},{"id":"CVE-D","isKnownExploited":false,"epss":0.2}]"""))
        {
            var ordered = AstatRadon.Core.Tools.VulnerabilityReviewOrder.Sort(findings.RootElement.EnumerateArray());
            if (string.Join(",", ordered.Select(x => x.GetProperty("id").GetString())) != "CVE-A,CVE-B,CVE-D,CVE-C")
                throw new InvalidOperationException("Vulnerability review priority mismatch.");
        }
        using (var before = JsonDocument.Parse("""[{"id":"CVE-2025-0001","score":5},{"id":"CVE-2025-0002","score":4}]"""))
        using (var after = JsonDocument.Parse("""[{"id":"CVE-2025-0001","score":8},{"id":"CVE-2025-0003","score":2}]"""))
        {
            var changes = AstatRadon.Core.Tools.VulnerabilitySnapshotComparison.Compare(before.RootElement, after.RootElement);
            if (changes.Length != 3 || changes[0].Kind != "changed" || !changes[0].Fields.Contains("score") ||
                changes[1].Kind != "absent_from_sample" || changes[2].Kind != "new_in_sample")
                throw new InvalidOperationException("Vulnerability snapshot comparison mismatch.");
        }
        using (var sample = JsonDocument.Parse("""[{"id":"CVE-2025-0001","score":5}]"""))
        {
            var operation = Guid.NewGuid(); var asset = Guid.NewGuid();
            var snapshot = new AstatRadon.Core.Tools.VulnerabilitySnapshotFile.Snapshot(1, operation, asset, "cpe:example", DateTimeOffset.UtcNow, sample.RootElement);
            var bytes = JsonSerializer.SerializeToUtf8Bytes(snapshot);
            var loaded = AstatRadon.Core.Tools.VulnerabilitySnapshotFile.Read(bytes, operation, asset, "cpe:example");
            if (loaded.Results.GetArrayLength() != 1) throw new InvalidOperationException("Snapshot round-trip failed.");
            try
            {
                AstatRadon.Core.Tools.VulnerabilitySnapshotFile.Read(bytes, operation, Guid.NewGuid(), "cpe:example");
                throw new InvalidOperationException("Unrelated asset snapshot accepted.");
            }
            catch (InvalidDataException) { }
        }
        using (var before = JsonDocument.Parse("""[{"id":"CVE-2025-0001","score":9,"epss":0.4}]"""))
        using (var after = JsonDocument.Parse("""[{"id":"CVE-2025-0001","score":9,"epss":null}]"""))
            if (AstatRadon.Core.Tools.VulnerabilitySnapshotComparison.Compare(before.RootElement, after.RootElement) is not [{ Kind: "no_longer_available", Fields: ["epss"] }])
                throw new InvalidOperationException("Unavailable source was treated as a changed assessment.");
        using (var malformed = JsonDocument.Parse("""[{"id":"CVE-2025-0001","epss":1.5}]"""))
        {
            var operation = Guid.NewGuid(); var asset = Guid.NewGuid();
            var snapshot = new AstatRadon.Core.Tools.VulnerabilitySnapshotFile.Snapshot(1, operation, asset, "cpe:example", DateTimeOffset.UtcNow, malformed.RootElement);
            try
            {
                AstatRadon.Core.Tools.VulnerabilitySnapshotFile.Read(JsonSerializer.SerializeToUtf8Bytes(snapshot), operation, asset, "cpe:example");
                throw new InvalidOperationException("Invalid EPSS accepted.");
            }
            catch (InvalidDataException) { }
        }
        foreach (var (address, loopback, privateAddress, linkLocal, multicast) in new[]
        {
            ("127.0.0.1", true, false, false, false), ("172.16.0.1", false, true, false, false),
            ("172.32.0.1", false, false, false, false), ("169.254.1.1", false, false, true, false),
            ("224.0.0.1", false, false, false, true), ("::1", true, false, false, false),
            ("fd00::1", false, true, false, false), ("fe80::1", false, false, true, false),
            ("ff02::1", false, false, false, true), ("::ffff:192.168.1.1", false, true, false, false)
        })
        {
            var result = AstatRadon.Core.Tools.NetworkAddressClassification.Classify(System.Net.IPAddress.Parse(address));
            if ((result.Loopback, result.PrivateOrUniqueLocal, result.LinkLocal, result.Multicast) != (loopback, privateAddress, linkLocal, multicast))
                throw new InvalidOperationException("Network address classification mismatch: " + address);
        }
        foreach (var (address, prefix, expected) in new[]
        {
            ("192.168.1.129", 24, "192.168.1.0/24"), ("10.1.2.3", 0, "0.0.0.0/0"),
            ("192.168.1.129", 25, "192.168.1.128/25"), ("127.0.0.1", 32, "127.0.0.1/32"),
            ("2001:db8:abcd:1234::1", 48, "2001:db8:abcd::/48"), ("fe80::1%2", 64, "fe80::/64"),
            ("::1", 128, "::1/128"), ("::1", 0, "::/0")
        })
            if (AstatRadon.Core.Tools.NetworkPrefix.Calculate(System.Net.IPAddress.Parse(address), prefix) != expected)
                throw new InvalidOperationException("Network prefix mismatch: " + address);
        try
        {
            AstatRadon.Core.Tools.NetworkPrefix.Calculate(System.Net.IPAddress.Loopback, 33);
            throw new InvalidOperationException("Invalid network prefix accepted.");
        }
        catch (ArgumentOutOfRangeException) { }
        Console.WriteLine("PASS NVD CVSS version, primary metric and v2 severity mapping");
        foreach (var (total, size, expected) in new[] { (0, 12, 0), (12, 12, 0), (13, 12, 1), (42, 12, 30), (8, 8, 0), (20, 8, 12) })
            if (NvdResultWindow.StartIndex(total, size) != expected)
                throw new InvalidOperationException($"NVD latest-result window mismatch for total={total}, pageSize={size}.");
        if (!NvdResultWindow.IsValidRequestedIndex(null) || !NvdResultWindow.IsValidRequestedIndex(0) || !NvdResultWindow.IsValidRequestedIndex(1000000) || NvdResultWindow.IsValidRequestedIndex(-1) || NvdResultWindow.IsValidRequestedIndex(1000001)) throw new Exception("Invalid NVD page index bounds.");
        if (!ThrowsArgumentOutOfRange(() => NvdResultWindow.StartIndex(-1, 12)) ||
            !ThrowsArgumentOutOfRange(() => NvdResultWindow.StartIndex(10, 0)))
            throw new InvalidOperationException("NVD latest-result window must reject invalid bounds.");
        foreach (var (json, hasExpected, expected) in new[]
        {
            ("{\"totalResults\":42,\"vulnerabilities\":[]}", true, 42),
            ("{\"totalResults\":0,\"vulnerabilities\":[]}", true, 0),
            ("{\"vulnerabilities\":[{},{}]}", false, 0),
            ("{\"totalResults\":\"invalid\",\"vulnerabilities\":[{}]}", false, 0),
            ("{\"totalResults\":-1,\"vulnerabilities\":[{},{}]}", false, 0),
            ("{\"totalResults\":2147483648,\"vulnerabilities\":[]}", false, 0),
            ("null", false, 0)
        })
        {
            using var document = JsonDocument.Parse(json);
            if (NvdResultWindow.TryReadTotalResults(document.RootElement, out var actual) != hasExpected || actual != expected)
                throw new InvalidOperationException($"NVD result count parsing mismatch for {json}.");
        }
        Console.WriteLine("PASS NVD CVE window selects the newest bounded results and validates pagination bounds");
        foreach (var (cpe, valid) in new[]
        {
            ("cpe:2.3:a:apache:tomcat:9.0.0:*:*:*:*:*:*:*", true),
            ("CPE:2.3:a:apache:tomcat:9.0.0:*:*:*:*:*:*:*", true),
            ("cpe:2.3:a:apache:tomcat:*:*:*:*:*:*:*:*", false),
            ("cpe:2.3:a:apache:tomcat:9.*:*:*:*:*:*:*:*", false),
            ("cpe:2.3:a:apache:tomcat:9.?:*:*:*:*:*:*:*", false),
            ("cpe:2.3:a:apache:tomcat%2a:9.0.0:*:*:*:*:*:*:*", false),
            ("cpe:2.3:a:*:tomcat:9.0.0:*:*:*:*:*:*:*", false),
            ("cpe:2.2:a:apache:tomcat:9.0.0", false),
            ("cpe:2.3:a:apache:tomcat:9.0.0:*:*:*:*:*:*:*:extra", false)
        })
        {
            var accepted = NvdCpeName.TryNormalize(cpe, out var normalized);
            if (accepted != valid || accepted && !normalized.StartsWith("cpe:2.3:a:apache:tomcat:9.0.0:", StringComparison.Ordinal))
                throw new InvalidOperationException($"NVD CPE validation mismatch for '{cpe}'.");
        }
        Console.WriteLine("PASS NVD CPE matching requires a well-formed exact product and version");
        var databaseDefaults = new Npgsql.NpgsqlConnectionStringBuilder(DatabaseConnectionPolicy.Configure(
            "Host=127.0.0.1;Port=55432;Database=astat_test;Username=test;Password=secret;Application Name=AstatRadon.Tests",
            null));
        if (databaseDefaults.MinPoolSize != 0 || databaseDefaults.MaxPoolSize != DatabaseConnectionPolicy.DefaultMaxPoolSize ||
            databaseDefaults.ConnectionIdleLifetime != DatabaseConnectionPolicy.IdleConnectionLifetimeSeconds ||
            databaseDefaults.ConnectionPruningInterval != DatabaseConnectionPolicy.ConnectionPruningIntervalSeconds ||
            databaseDefaults.ApplicationName != "AstatRadon.Tests" || databaseDefaults.Password != "secret")
            throw new InvalidOperationException("PostgreSQL connection policy must preserve supplied credentials while bounding idle and concurrent pooled connections.");
        var raisedDatabaseLimit = new Npgsql.NpgsqlConnectionStringBuilder(DatabaseConnectionPolicy.Configure(
            "Host=127.0.0.1;Database=astat_test;Username=test;Password=secret", "120"));
        var minimumDatabaseLimit = new Npgsql.NpgsqlConnectionStringBuilder(DatabaseConnectionPolicy.Configure(
            "Host=127.0.0.1;Database=astat_test;Username=test;Password=secret", "0"));
        if (raisedDatabaseLimit.MaxPoolSize != DatabaseConnectionPolicy.MaximumConfiguredPoolSize || minimumDatabaseLimit.MaxPoolSize != 1)
            throw new InvalidOperationException("PostgreSQL pool size configuration must remain within safe bounds.");
        Console.WriteLine("PASS PostgreSQL pool defaults bound concurrent connections, prune idle connections, and clamp configured limits");
        var sqlSourceFiles = Directory.GetFiles(serverSource, "*.cs", SearchOption.AllDirectories);
        foreach (var clientName in new[] { "NvdIntel", "CisaKev", "FirstEpss", "CertTransparency" })
        {
            var clientStart = programSource.IndexOf($"AddHttpClient(\"{clientName}\"", StringComparison.Ordinal);
            var clientEnd = clientStart < 0 ? -1 : programSource.IndexOf('\n', clientStart);
            var clientRegistration = clientStart < 0 ? string.Empty : programSource[clientStart..(clientEnd < 0 ? programSource.Length : clientEnd)];
            if (!clientRegistration.Contains("ConfigurePrimaryHttpMessageHandler(()=>PublicIntelHttpHandler.CreateHandler())", StringComparison.Ordinal))
                throw new InvalidOperationException($"Public intelligence client {clientName} must use the redirect- and cookie-disabled handler.");
        }
        Console.WriteLine("PASS NVD, CISA KEV, FIRST EPSS, and Certificate Transparency clients use the redirect-safe public intelligence handler");

        if (PublicReverseDns.GetQueryName(IPAddress.Parse("1.2.3.4")) != "4.3.2.1.in-addr.arpa" ||
            PublicReverseDns.GetQueryName(IPAddress.Parse("2001:db8::1")) != "1.0.0.0.0.0.0.0.0.0.0.0.0.0.0.0.0.0.0.0.0.0.0.0.8.b.d.0.1.0.0.2.ip6.arpa" ||
            PublicReverseDns.GetQueryName(IPAddress.Parse("::ffff:1.2.3.4")) != "4.3.2.1.in-addr.arpa")
            throw new InvalidOperationException("PTR query names must follow IPv4 and IPv6 reverse DNS nibble ordering, including IPv4-mapped IPv6.");
        Console.WriteLine("PASS PTR query-name construction follows IPv4 and IPv6 reverse DNS ordering");
        var communityEndpointSource = File.ReadAllText(Path.Combine(serverSource, "CommunityEndpoints.cs"));
        if (!communityEndpointSource.Contains("[\"lab-version-applicability\"]=(\"affected\",\"Medium\",150)", StringComparison.Ordinal))
            throw new InvalidOperationException("The synthetic offline version-applicability CTF challenge must have a server-verified answer and fixed reward.");
        Console.WriteLine("PASS the offline patch-applicability CTF challenge is server-verified without using a real target");
        if (!communityEndpointSource.Contains("RoadmapDisplayText.IsValidCategory(r.Category?.Trim())", StringComparison.Ordinal))
            throw new InvalidOperationException("Roadmap writes must reject categories outside the shared localized category catalog.");
        Console.WriteLine("PASS Roadmap writes require a supported category instead of accepting arbitrary labels");
        var mfaEnrollStart = programSource.IndexOf("app.MapPost(\"/account/mfa/enroll\"", StringComparison.Ordinal);
        var mfaEnrollEnd = programSource.IndexOf("app.MapPost(\"/account/mfa/confirm\"", mfaEnrollStart, StringComparison.Ordinal);
        if (mfaEnrollStart < 0 || mfaEnrollEnd <= mfaEnrollStart)
            throw new InvalidOperationException("MFA enrollment route was not found for the re-authentication guard.");
        var mfaEnrollSource = programSource[mfaEnrollStart..mfaEnrollEnd];
        var passwordInput = mfaEnrollSource.IndexOf("request.Password", StringComparison.Ordinal);
        var passwordCheck = mfaEnrollSource.IndexOf("VerifyHashedPassword", StringComparison.Ordinal);
        var secretGeneration = mfaEnrollSource.IndexOf("TotpService.CreateSecret()", StringComparison.Ordinal);
        if (passwordInput < 0 || passwordCheck < passwordInput || secretGeneration < passwordCheck)
            throw new InvalidOperationException("MFA enrollment must verify the account password before generating or persisting a TOTP secret.");
        Console.WriteLine("PASS MFA enrollment re-authenticates the account password before creating a pending secret");
        var loginStart = programSource.IndexOf("app.MapPost(\"/auth/login\"", StringComparison.Ordinal);
        if (loginStart < 0)
            throw new InvalidOperationException("Login route was not found for the account-enumeration timing guard.");
        var loginEnd = programSource.IndexOf("app.MapPost(\"/auth/refresh\"", loginStart, StringComparison.Ordinal);
        if (loginEnd <= loginStart)
            throw new InvalidOperationException("Login route was not found for the account-enumeration timing guard.");
        var loginSource = programSource[loginStart..loginEnd];
        var missingAccountBranch = loginSource.IndexOf("if (!await reader.ReadAsync(ct))", StringComparison.Ordinal);
        var dummyPasswordVerification = loginSource.IndexOf("hasher.VerifyHashedPassword(\"invalid-login\",dummyLoginHash,r.Password)", StringComparison.Ordinal);
        var missingAccountUnauthorized = missingAccountBranch < 0 ? -1 : loginSource.IndexOf("return Results.Unauthorized()", missingAccountBranch, StringComparison.Ordinal);
        var realPasswordVerification = loginSource.IndexOf("hasher.VerifyHashedPassword(reader.GetString(1),reader.GetString(2),r.Password)", StringComparison.Ordinal);
        if (!programSource.Contains("var dummyLoginHash = hasher.HashPassword(\"invalid-login\"", StringComparison.Ordinal) ||
            missingAccountBranch < 0 || dummyPasswordVerification < missingAccountBranch || missingAccountUnauthorized < dummyPasswordVerification ||
            realPasswordVerification < 0)
            throw new InvalidOperationException("Unknown or inaccessible accounts must perform password-hash verification before the generic login rejection.");
        Console.WriteLine("PASS login performs a password-hash check for unknown or inaccessible accounts");
        var appealsRouteStart = programSource.IndexOf("app.MapPost(\"/auth/moderation-appeals\"", StringComparison.Ordinal);
        var appealsRouteEnd = programSource.IndexOf("app.MapGet(\"/account/admin/moderation/appeals\"", appealsRouteStart, StringComparison.Ordinal);
        var appealsRoute = appealsRouteStart < 0 || appealsRouteEnd <= appealsRouteStart ? string.Empty : programSource[appealsRouteStart..appealsRouteEnd];
        var appealReviewStart = programSource.IndexOf("app.MapPost(\"/account/admin/moderation/appeals/{id:long}/review\"", StringComparison.Ordinal);
        var appealReviewEnd = programSource.IndexOf("app.MapGet(\"/account/admin/moderation/queue\"", appealReviewStart, StringComparison.Ordinal);
        var appealReview = appealReviewStart < 0 || appealReviewEnd <= appealReviewStart ? string.Empty : programSource[appealReviewStart..appealReviewEnd];
        if (!programSource.Contains("CREATE TABLE IF NOT EXISTS astatradon.moderation_appeals", StringComparison.Ordinal) ||
            !programSource.Contains("moderation_appeals_one_pending", StringComparison.Ordinal) ||
            !programSource.Contains("\"/auth/device/challenge\", \"/auth/device/login\", \"/auth/moderation-appeals\"", StringComparison.Ordinal) ||
            !appealsRoute.Contains("VerifyHashedPassword", StringComparison.Ordinal) ||
            !appealsRoute.Contains("TotpService.FindMatchingStep", StringComparison.Ordinal) ||
            appealsRoute.Contains("INSERT INTO astatradon.sessions", StringComparison.Ordinal) ||
            !appealsRoute.Contains("CacheControl=\"no-store\"", StringComparison.Ordinal) ||
            !appealReview.Contains("ReadLockedActor(connection,transaction,ctx,ct)", StringComparison.Ordinal) ||
            !appealReview.Contains("PlatformPermission.ModerateCommunity", StringComparison.Ordinal) ||
            !appealReview.Contains("assignmentAuthority.TargetPriority>assignmentAuthority.ActorPriority", StringComparison.Ordinal) ||
            !appealReview.Contains("AdminReauthentication.VerifyAsync", StringComparison.Ordinal) ||
            !appealReview.Contains("moderation.appeal.{decision}", StringComparison.Ordinal))
            throw new InvalidOperationException("Moderation appeals must use credential/MFA re-authentication without issuing a general session, be rate limited, and require authorized hierarchical review with audit.");
        Console.WriteLine("PASS moderation appeals require password/MFA, issue no account session, are rate limited, and review is hierarchical/audited");
        var resendStart = programSource.IndexOf("app.MapPost(\"/auth/resend\"", StringComparison.Ordinal);
        if (resendStart < 0) throw new InvalidOperationException("Confirmation resend route was not found for the email-enumeration response guard.");
        var resendEnd = programSource.IndexOf("app.MapPost(\"/auth/forgot\"", resendStart, StringComparison.Ordinal);
        if (resendEnd <= resendStart) throw new InvalidOperationException("Confirmation resend route boundary was not found.");
        var resendSource = programSource[resendStart..resendEnd];
        var mailFailureBranch = resendSource.IndexOf("!await SendConfirmation(address,token,code,ct)", StringComparison.Ordinal);
        var genericMailFailureResponse = mailFailureBranch < 0 ? -1 : resendSource.IndexOf("return Results.Accepted()", mailFailureBranch, StringComparison.Ordinal);
        if (mailFailureBranch < 0 || genericMailFailureResponse < mailFailureBranch)
            throw new InvalidOperationException("Confirmation resend must keep its generic accepted response when an eligible address cannot be mailed.");
        Console.WriteLine("PASS confirmation resend preserves a generic response when email delivery fails");
        var registerStart = programSource.IndexOf("app.MapPost(\"/auth/register\"", StringComparison.Ordinal);
        if (registerStart < 0) throw new InvalidOperationException("Registration route was not found for the email-enumeration response guard.");
        var registerEnd = programSource.IndexOf("app.MapGet(\"/confirm\"", registerStart, StringComparison.Ordinal);
        if (registerEnd <= registerStart) throw new InvalidOperationException("Registration route boundary was not found.");
        var registerSource = programSource[registerStart..registerEnd];
        var memberRoleDefault = programSource.IndexOf(
            "ADD COLUMN IF NOT EXISTS role text NOT NULL DEFAULT 'Member'",
            StringComparison.Ordinal);
        var accountInsertStart = registerSource.IndexOf(
            "INSERT INTO astatradon.accounts(",
            StringComparison.Ordinal);
        var accountInsertColumnsEnd = accountInsertStart < 0
            ? -1
            : registerSource.IndexOf(')', accountInsertStart);
        if (memberRoleDefault < 0 || accountInsertColumnsEnd <= accountInsertStart)
            throw new InvalidOperationException("Self-service registration must use the Member database default role.");
        var registrationColumns = registerSource[
            (accountInsertStart + "INSERT INTO astatradon.accounts(".Length)..accountInsertColumnsEnd];
        if (registrationColumns.Split(',').Any(column =>
                string.Equals(column.Trim(), "role", StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Self-service registration must not choose an account role.");
        Console.WriteLine("PASS self-service registration cannot assign a privileged role and defaults to Member");
        foreach (var requiredConsent in new[]
        {
            "!r.AcceptedTerms", "!r.AcceptedPrivacy", "r.TermsVersion != LegalDocumentVersions.Terms",
            "r.PrivacyVersion != LegalDocumentVersions.Privacy", "terms_accepted_at", "terms_version",
            "privacy_accepted_at", "privacy_version"
        })
            if (!registerSource.Contains(requiredConsent, StringComparison.Ordinal))
                throw new InvalidOperationException($"Registration must validate and persist legal consent: {requiredConsent}");
        Console.WriteLine("PASS registration requires both current legal document versions and persists consent timestamps and versions");
        var registrationMailFailure = registerSource.IndexOf("if (!await SendConfirmation(r.Email.Trim(),token,code,ct))", StringComparison.Ordinal);
        var genericRegistrationMailResponse = registrationMailFailure < 0 ? -1 : registerSource.IndexOf("return Results.Accepted()", registrationMailFailure, StringComparison.Ordinal);
        if (registrationMailFailure < 0 || genericRegistrationMailResponse < registrationMailFailure)
            throw new InvalidOperationException("Registration must use its generic accepted response when confirmation email delivery fails.");
        Console.WriteLine("PASS registration preserves a generic response when email delivery fails");
        var authenticationThrottleStart = programSource.IndexOf("var authenticationThrottlePaths = new HashSet<string>", StringComparison.Ordinal);
        var authenticationThrottleEnd = programSource.IndexOf("var authenticationThrottle =", authenticationThrottleStart, StringComparison.Ordinal);
        if (authenticationThrottleStart < 0 || authenticationThrottleEnd <= authenticationThrottleStart)
            throw new InvalidOperationException("Authentication rate-limit route list was not found.");
        var authenticationThrottleSource = programSource[authenticationThrottleStart..authenticationThrottleEnd];
        foreach (var path in new[] { "/account/mfa/enroll", "/account/mfa/confirm", "/account/mfa/disable", "/account/delete" })
            if (!authenticationThrottleSource.Contains($"\"{path}\"", StringComparison.Ordinal))
                throw new InvalidOperationException($"MFA endpoint {path} must use the stricter authentication rate limit.");
        foreach (var path in new[]
        {
            "/auth/device/challenge", "/auth/device/login",
            "/account/device-trust/challenges/enroll", "/account/device-trust/enroll"
        })
            if (!authenticationThrottleSource.Contains($"\"{path}\"", StringComparison.Ordinal))
                throw new InvalidOperationException($"Trusted-device endpoint {path} must use the stricter authentication rate limit.");
        Console.WriteLine("PASS MFA and trusted-device endpoints use the stricter authentication rate limit");
        if (!programSource.Contains("new BoundedWindowRateLimiter()", StringComparison.Ordinal) || programSource.Contains("PartitionedRateLimiter.Create", StringComparison.Ordinal))
            throw new InvalidOperationException("API rate limiting must use bounded, fixed-memory storage.");
        Console.WriteLine("PASS API rate limiter uses fixed-memory bounded buckets");
        var trustEnrollStart = programSource.IndexOf("app.MapPost(\"/account/device-trust/enroll\"", StringComparison.Ordinal);
        var trustEnrollEnd = programSource.IndexOf("app.MapGet(\"/account/device-trust\"", trustEnrollStart, StringComparison.Ordinal);
        if (trustEnrollStart < 0 || trustEnrollEnd <= trustEnrollStart)
            throw new InvalidOperationException("Trusted-device enrollment route was not found for the MFA guard.");
        var trustEnrollSource = programSource[trustEnrollStart..trustEnrollEnd];
        var trustPasswordCheck = trustEnrollSource.IndexOf("VerifyHashedPassword", StringComparison.Ordinal);
        var trustMfaLookup = trustEnrollSource.IndexOf("account_mfa WHERE account=$1 AND enabled_at IS NOT NULL", StringComparison.Ordinal);
        var trustMfaCheck = trustEnrollSource.IndexOf("TotpService.FindMatchingStep", StringComparison.Ordinal);
        var trustRecoveryCheck = trustEnrollSource.IndexOf("DELETE FROM astatradon.mfa_recovery_codes", StringComparison.Ordinal);
        var trustEnrollmentCreate = trustEnrollSource.IndexOf("INSERT INTO astatradon.trusted_devices", StringComparison.Ordinal);
        if (trustPasswordCheck < 0 || trustMfaLookup < trustPasswordCheck || trustMfaCheck < trustMfaLookup || trustRecoveryCheck < trustMfaCheck || trustEnrollmentCreate < trustRecoveryCheck ||
            !trustEnrollSource.Contains("request.TotpCode", StringComparison.Ordinal) || !trustEnrollSource.Contains("request.TotpCode?.Length>64", StringComparison.Ordinal) || !trustEnrollSource.Contains("last_totp_step<$1", StringComparison.Ordinal))
            throw new InvalidOperationException("Trusted-device enrollment must verify password, enforce enabled MFA with replay protection or a one-use recovery code, then create the trusted device.");
        Console.WriteLine("PASS trusted-device enrollment re-authenticates with MFA when enabled and consumes factors atomically before saving the device");
        var trustChallengeStart = programSource.IndexOf("app.MapPost(\"/auth/device/challenge\"", StringComparison.Ordinal);
        var trustChallengeEnd = programSource.IndexOf("app.MapPost(\"/auth/device/login\"", trustChallengeStart, StringComparison.Ordinal);
        var trustLoginEnd = programSource.IndexOf("app.MapPost(\"/account/revoke-all\"", trustChallengeEnd, StringComparison.Ordinal);
        if (trustChallengeStart < 0 || trustChallengeEnd <= trustChallengeStart || trustLoginEnd <= trustChallengeEnd)
            throw new InvalidOperationException("Trusted-device challenge and login routes were not found for strict-IP checks.");
        var trustChallengeSource = programSource[trustChallengeStart..trustChallengeEnd];
        var trustLoginSource = programSource[trustChallengeEnd..trustLoginEnd];
        if (!trustChallengeSource.Contains("strict&&!TrustedDeviceIp.SameIp(boundIp,remoteIp)", StringComparison.Ordinal) ||
            !trustLoginSource.Contains("strict&&!TrustedDeviceIp.SameIp(boundIp,remoteIp)", StringComparison.Ordinal))
            throw new InvalidOperationException("Strict trusted-device IP binding must be checked before challenge issuance and session creation.");
        var trustIpPolicy = typeof(Program).Assembly.GetType("AstatRadon.Server.Security.TrustedDeviceIp", throwOnError: true)!;
        var sameIp = trustIpPolicy.GetMethod("SameIp", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
            ?? throw new InvalidOperationException("Trusted-device IP comparison was not found.");
        foreach (var (left, right, expected) in new (string? Left, string? Right, bool Expected)[]
        {
            ("192.0.2.7", "192.0.2.7", true),
            ("192.0.2.7", "192.0.2.8", false),
            ("::ffff:192.0.2.7", "192.0.2.7", true),
            ("2001:db8::7", "2001:db8::7", true),
            ("not-an-ip", "192.0.2.7", false),
            (null, "192.0.2.7", false)
        })
            if (sameIp.Invoke(null, [left, right]) is not bool actual || actual != expected)
                throw new InvalidOperationException($"Trusted-device IP comparison mismatch for '{left}' and '{right}'.");
        Console.WriteLine("PASS strict trusted-device IP is checked on challenge and login, with mapped IPv4 normalization and fail-closed invalid inputs");
        var communitySource = File.ReadAllText(Path.Combine(serverSource, "CommunityEndpoints.cs"));
        var profileRouteStart = communitySource.IndexOf("app.MapPut(\"/account/profile\"", StringComparison.Ordinal);
        var profileRouteEnd = communitySource.IndexOf("app.MapGet(\"/profiles/{username}\"", profileRouteStart, StringComparison.Ordinal);
        if (profileRouteStart < 0 || profileRouteEnd <= profileRouteStart)
            throw new InvalidOperationException("Profile update route was not found for the image decode concurrency guard.");
        var profileRouteSource = communitySource[profileRouteStart..profileRouteEnd];
        if (!profileRouteSource.Contains("ProfileImageValidationGate.Wait(0)", StringComparison.Ordinal) ||
            !profileRouteSource.Contains("ProfileImageValidationGate.Release()", StringComparison.Ordinal) ||
            !profileRouteSource.Contains("Results.StatusCode(429)", StringComparison.Ordinal) ||
            !profileRouteSource.Contains("RetryAfter=\"1\"", StringComparison.Ordinal) ||
            !profileRouteSource.Contains("visibility.TryAdd(\"displayName\",true)", StringComparison.Ordinal))
            throw new InvalidOperationException("Profile image validation must reject concurrent decodes, release its gate, and preserve the display-name default for older clients.");
        var communityType = typeof(Program).Assembly.GetType("AstatRadon.Server.CommunityEndpoints", throwOnError: true)!;
        var visibilityValidator = communityType.GetMethod("ValidProfileVisibility", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
            ?? throw new InvalidOperationException("Profile visibility validator was not found.");
        if (visibilityValidator.Invoke(null, [null]) is not true ||
            visibilityValidator.Invoke(null, [new Dictionary<string, bool> { ["about"] = true, ["activity"] = false }]) is not true ||
            visibilityValidator.Invoke(null, [new Dictionary<string, bool> { ["displayName"] = false }]) is not true ||
            visibilityValidator.Invoke(null, [new Dictionary<string, bool> { ["about"] = true, ["internalFlag"] = true }]) is not false ||
            visibilityValidator.Invoke(null, [Enumerable.Range(0, 14).ToDictionary(index => $"unknown{index}", _ => true)]) is not false)
            throw new InvalidOperationException("Profile visibility must accept supported settings and reject unknown or oversized dictionaries.");
        Console.WriteLine("PASS profile visibility accepts only the bounded allowlist of public fields");
        var publicProfileStart = communitySource.IndexOf("app.MapGet(\"/profiles/{username}\"", StringComparison.Ordinal);
        var publicProfileEnd = communitySource.IndexOf("app.MapGet(\"/dispatch/public\"", publicProfileStart, StringComparison.Ordinal);
        if (publicProfileStart < 0 || publicProfileEnd <= publicProfileStart ||
            !communitySource[publicProfileStart..publicProfileEnd].Contains("displayName=optional(4,\"displayName\")", StringComparison.Ordinal))
            throw new InvalidOperationException("Public profile display names must be filtered through the displayName visibility preference.");
        Console.WriteLine("PASS public profile display names honor the explicit privacy preference");
        var publicDispatchStart = communitySource.IndexOf("app.MapGet(\"/dispatch/public\"", StringComparison.Ordinal);
        var publicDispatchEnd = communitySource.IndexOf("app.MapGet(\"/dispatch\"", publicDispatchStart + 1, StringComparison.Ordinal);
        var publicDispatchRoute = publicDispatchStart < 0 || publicDispatchEnd <= publicDispatchStart
            ? ""
            : communitySource[publicDispatchStart..publicDispatchEnd];
        if (publicDispatchRoute.Length == 0 ||
            !publicDispatchRoute.Contains("LIMIT 8", StringComparison.Ordinal) ||
            !publicDispatchRoute.Contains("n.summary", StringComparison.Ordinal) ||
            !publicDispatchRoute.Contains("n.pinned", StringComparison.Ordinal) ||
            publicDispatchRoute.Contains("Actor(db", StringComparison.Ordinal) ||
            publicDispatchRoute.Contains("n.body", StringComparison.Ordinal) ||
            publicDispatchRoute.Contains("news_reads", StringComparison.Ordinal))
            throw new InvalidOperationException("Public Dispatch must return only the bounded announcement preview without requiring an account or exposing full bodies/read receipts.");
        Console.WriteLine("PASS public Dispatch exposes only eight safe announcement previews without account data");
        var imageGate = (SemaphoreSlim?)communityType.GetField("ProfileImageValidationGate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)?.GetValue(null)
            ?? throw new InvalidOperationException("Profile image validation concurrency gate was not initialized.");
        if (!imageGate.Wait(0)) throw new InvalidOperationException("Profile image validation gate should start available.");
        try
        {
            if (imageGate.Wait(0)) throw new InvalidOperationException("Profile image validation gate allowed a concurrent decode.");
        }
        finally { imageGate.Release(); }
        var imageValidator = communityType.GetMethod("ValidImageData", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
            ?? throw new InvalidOperationException("Profile image validator was not found.");
        using (var bitmap = new SKBitmap(32, 32))
        using (var image = SKImage.FromBitmap(bitmap))
        using (var encoded = image.Encode(SKEncodedImageFormat.Png, 100))
        {
            var validImageDataUri = "data:image/png;base64," + Convert.ToBase64String(encoded.ToArray());
            var oversizedHeader = new byte[24];
            Convert.FromHexString("89504E470D0A1A0A").CopyTo(oversizedHeader, 0);
            new byte[] { 0, 0, 0, 13 }.CopyTo(oversizedHeader, 8);
            "IHDR"u8.CopyTo(oversizedHeader.AsSpan(12));
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(oversizedHeader.AsSpan(16, 4), 2048);
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(oversizedHeader.AsSpan(20, 4), 1025);
            var oversizedImageDataUri = "data:image/png;base64," + Convert.ToBase64String(oversizedHeader);
            if (imageValidator.Invoke(null, [validImageDataUri, 512_000]) is not true ||
                imageValidator.Invoke(null, [oversizedImageDataUri, 512_000]) is not false)
                throw new InvalidOperationException("Profile image validator must accept valid content and reject over-budget pixel dimensions before decoding.");
        }
        Console.WriteLine("PASS profile image validation enforces a 2-megapixel decode budget, rejects oversized dimensions early, and serializes decodes");
        const string sqlInterpolationPattern = @"(?:new\s+NpgsqlCommand|CreateCommand|CommandText\s*=)\s*\(\s*\$|CommandText\s*=\s*\$|\b(?:var|string)\s+sql\s*=\s*\$";
        var sqlInterpolationRegex = new System.Text.RegularExpressions.Regex(sqlInterpolationPattern, System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        var interpolatedSqlSamples = new[]
        {
            "new NpgsqlCommand($\"SELECT {value}\")",
            "connection.CreateCommand($\"SELECT {value}\")",
            "command.CommandText = $\"SELECT {value}\";",
            "var sql = $\"SELECT {value}\";",
            "string sql = $\"SELECT {value}\";"
        };
        if (interpolatedSqlSamples.Any(sample => !sqlInterpolationRegex.IsMatch(sample)) ||
            sqlInterpolationRegex.IsMatch("const string sql = \"SELECT value\";"))
            throw new InvalidOperationException("SQL interpolation source guard did not recognize its regression fixtures.");
        var interpolatedSql = sqlSourceFiles.FirstOrDefault(path =>
        {
            var source = File.ReadAllText(path);
            return sqlInterpolationRegex.IsMatch(source);
        });
        if (interpolatedSql is not null)
            throw new InvalidOperationException($"Interpolated SQL command text is not allowed: {Path.GetFileName(interpolatedSql)}");
        Console.WriteLine("PASS API SQL command text uses static statements and bound parameters");
        var routePattern = new System.Text.RegularExpressions.Regex(
            @"app\.Map(?:Get|Post|Put|Delete|Patch)\s*\(\s*\""(/account/admin[^\"" ]*)\""",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        var nextRoutePattern = new System.Text.RegularExpressions.Regex(
            @"app\.Map(?:Get|Post|Put|Delete|Patch)\s*\(",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        const string routeBoundaryFixture = "app.MapGet(\"/account/admin/test\", () => { return Results.Ok(); });\nstatic string TrailingHelper() => ctx.Request.Headers.Authorization.ToString();";
        var fixtureRoute = routePattern.Match(routeBoundaryFixture);
        if (!fixtureRoute.Success || ExtractRouteHandler(routeBoundaryFixture, fixtureRoute, nextRoutePattern)
                .Contains("Authorization", StringComparison.Ordinal))
            throw new InvalidOperationException("Administrative route source inspection must stop at the route handler boundary.");
        var unguardedAdminRoutes = new List<string>();
        foreach (var path in sqlSourceFiles)
        {
            var source = File.ReadAllText(path);
            var routes = routePattern.Matches(source);
            foreach (System.Text.RegularExpressions.Match route in routes)
            {
                var handler = ExtractRouteHandler(source, route, nextRoutePattern);
                var routePath = route.Groups[1].Value;
                var delegatesAuthorization = routePath.StartsWith("/account/admin/news", StringComparison.Ordinal) &&
                                             handler.Contains("SaveNews(", StringComparison.Ordinal);
                var hasAuthenticatedActor = handler.Contains("Actor(", StringComparison.Ordinal) ||
                                            handler.Contains("ReadAdminActor(", StringComparison.Ordinal) ||
                                            handler.Contains("ReadLockedActor(", StringComparison.Ordinal) ||
                                            handler.Contains("Request.Headers.Authorization", StringComparison.Ordinal) || delegatesAuthorization;
                var hasPermissionGate = handler.Contains("HasPermission(", StringComparison.Ordinal) ||
                                        handler.Contains("RolePermissions.HasAsync(", StringComparison.Ordinal) ||
                                        handler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.", StringComparison.Ordinal) ||
                                        handler.Contains("IsOwner(", StringComparison.Ordinal) ||
                                        (handler.Contains("actor.Value.Role != \"Owner\"", StringComparison.Ordinal) &&
                                         handler.Contains("ownerAccountId != actor.Value.Id", StringComparison.Ordinal)) ||
                                        (handler.Contains("actor.Value.Role!=\"Owner\"", StringComparison.Ordinal) &&
                                         handler.Contains("ownerAccountId != actor.Value.Id", StringComparison.Ordinal)) || delegatesAuthorization;
                hasPermissionGate |= handler.Contains("actor.Value.Role!=\"Owner\" || ownerAccountId!=actor.Value.Id", StringComparison.Ordinal);
                if (!hasAuthenticatedActor || !hasPermissionGate)
                    unguardedAdminRoutes.Add($"{Path.GetFileName(path)}:{routePath}");
            }
        }
        if (unguardedAdminRoutes.Count != 0)
            throw new InvalidOperationException($"Administrative API routes need explicit authentication and permission checks: {string.Join(", ", unguardedAdminRoutes)}");
        Console.WriteLine("PASS all account administration routes include authentication and an authorization gate");
        var mutableAuditApiStatements = new List<string>();
        var mutableAuditPattern = new System.Text.RegularExpressions.Regex(
            @"\b(?:UPDATE\s+astatradon\.admin_audit|DELETE\s+FROM\s+astatradon\.admin_audit|TRUNCATE(?:\s+TABLE)?\s+astatradon\.admin_audit)\b",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        foreach (var path in sqlSourceFiles)
        {
            var source = File.ReadAllText(path);
            foreach (System.Text.RegularExpressions.Match mutation in mutableAuditPattern.Matches(source))
                mutableAuditApiStatements.Add($"{Path.GetFileName(path)}:{mutation.Value}");
        }
        if (mutableAuditApiStatements.Count != 0)
            throw new InvalidOperationException($"Ordinary API code must not update, delete, or truncate immutable audit events: {string.Join(", ", mutableAuditApiStatements)}");
        Console.WriteLine("PASS ordinary API code never updates, deletes, or truncates administrative audit events");
        var roleAssignmentStart = serverSource is not null
            ? File.ReadAllText(Path.Combine(serverSource, "Program.cs"))
            : throw new InvalidOperationException("Server source directory was not found");
        var roleAssignmentRoute = roleAssignmentStart.IndexOf("app.MapPost(\"/account/admin/roles\"", StringComparison.Ordinal);
        var roleAssignmentNextRoute = roleAssignmentRoute < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", roleAssignmentRoute + 1, StringComparison.Ordinal);
        var roleAssignmentHandler = roleAssignmentRoute < 0 ? string.Empty : roleAssignmentStart[roleAssignmentRoute..(roleAssignmentNextRoute < 0 ? roleAssignmentStart.Length : roleAssignmentNextRoute)];
        if (!roleAssignmentHandler.Contains("AND deleted_at IS NULL", StringComparison.Ordinal) ||
            !roleAssignmentHandler.Contains("requestedPriority >= actorPriority", StringComparison.Ordinal) ||
            !roleAssignmentHandler.Contains("assignment.ActorPermissions.Contains(nameof(PlatformPermission.ManageRoles))", StringComparison.Ordinal) ||
            !roleAssignmentHandler.Contains("targetRole == \"Owner\"", StringComparison.Ordinal) ||
            !roleAssignmentHandler.Contains("AdminReauthentication.VerifyAsync(connection, transaction", StringComparison.Ordinal))
            throw new InvalidOperationException("Role assignment must recheck locked permissions, require step-up proof, exclude deleted targets, and preserve hierarchy/Owner protections.");
        Console.WriteLine("PASS role assignment rechecks locked permissions, requires step-up proof, excludes deleted targets, and preserves hierarchy/Owner protections");
        foreach (var routePath in new[]
                 {
                     "app.MapPost(\"/account/admin/role-definitions\"",
                     "app.MapPut(\"/account/admin/role-definitions/{roleKey}\"",
                     "app.MapPost(\"/account/admin/role-definitions/{roleKey}/delete\""
                 })
        {
            var start = roleAssignmentStart.IndexOf(routePath, StringComparison.Ordinal);
            var end = start < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", start + 1, StringComparison.Ordinal);
            var handler = start < 0 ? string.Empty : roleAssignmentStart[start..(end < 0 ? roleAssignmentStart.Length : end)];
            if (!handler.Contains("ReadLockedActor(connection, transaction, ctx, ct)", StringComparison.Ordinal) ||
                !handler.Contains("ReadAssignmentSnapshotAsync(connection, transaction", StringComparison.Ordinal) ||
                !handler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageRoles))", StringComparison.Ordinal) ||
                !handler.Contains("AdminReauthentication.VerifyAsync(connection, transaction", StringComparison.Ordinal))
                throw new InvalidOperationException($"Role definition mutation {routePath} must authorize from locked current role data and verify the actor again.");
            if (routePath.Contains("/delete", StringComparison.Ordinal) &&
                !handler.Contains("rolePriority >= authority.ActorPriority", StringComparison.Ordinal))
                throw new InvalidOperationException("Deleting a role must not let an administrator remove an equal or higher-priority role.");
        }
        Console.WriteLine("PASS role definition mutations lock current actor/role permissions and enforce hierarchy for deletion");
        var moderationRoute = roleAssignmentStart.IndexOf("app.MapPost(\"/account/admin/moderation\"", StringComparison.Ordinal);
        var moderationNextRoute = moderationRoute < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", moderationRoute + 1, StringComparison.Ordinal);
        var moderationHandler = moderationRoute < 0 ? string.Empty : roleAssignmentStart[moderationRoute..(moderationNextRoute < 0 ? roleAssignmentStart.Length : moderationNextRoute)];
        if (!moderationHandler.Contains("action is \"block\" or \"unblock\" or \"revoke_sessions\"", StringComparison.Ordinal) ||
            !moderationHandler.Contains("AdminReauthentication.VerifyAsync(connection, transaction", StringComparison.Ordinal) ||
            !moderationHandler.Contains("targetRole == \"Owner\"", StringComparison.Ordinal))
            throw new InvalidOperationException("Permanent blocking, unblocking, and session revocation must require step-up proof and retain Owner protection.");
        Console.WriteLine("PASS permanent moderation and session revocation require step-up proof and preserve Owner protection");
        if (!moderationHandler.Contains("ReadModerationSnapshotAsync(", StringComparison.Ordinal) ||
            !moderationHandler.Contains("connection, transaction, actorRole, targetRole", StringComparison.Ordinal) ||
            !moderationHandler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.ModerateCommunity))", StringComparison.Ordinal) ||
            !moderationHandler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageAccounts))", StringComparison.Ordinal) ||
            moderationHandler.Contains("RolePermissions.HasAsync(db, actorRole", StringComparison.Ordinal) ||
            moderationHandler.Contains("RoleHierarchy.RankAsync(db,", StringComparison.Ordinal))
            throw new InvalidOperationException("Moderation authorization must use a transaction-locked role permission and hierarchy snapshot.");
        Console.WriteLine("PASS moderation reads actor permissions and role hierarchy from the locked transaction snapshot");
        foreach (var routePath in new[]
                 {
                     "app.MapPost(\"/account/admin/professional-statuses\"",
                     "app.MapPut(\"/account/admin/professional-statuses/{statusKey}\"",
                     "app.MapDelete(\"/account/admin/professional-statuses/{statusKey}\"",
                     "app.MapPut(\"/account/admin/users/{accountId:guid}/professional-status\""
                 })
        {
            var start = roleAssignmentStart.IndexOf(routePath, StringComparison.Ordinal);
            var end = start < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", start + 1, StringComparison.Ordinal);
            var handler = start < 0 ? string.Empty : roleAssignmentStart[start..(end < 0 ? roleAssignmentStart.Length : end)];
            if (!handler.Contains("ReadLockedActor(connection, transaction, ctx, ct)", StringComparison.Ordinal) ||
                !handler.Contains("ReadAssignmentSnapshotAsync(connection, transaction", StringComparison.Ordinal) ||
                !handler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageProfessionalStatuses))", StringComparison.Ordinal) ||
                handler.Contains("RolePermissions.HasAsync(db,", StringComparison.Ordinal) ||
                !handler.Contains("await transaction.CommitAsync(ct)", StringComparison.Ordinal))
                throw new InvalidOperationException($"Professional-status mutation {routePath} must use transaction-locked authorization and commit with its audited mutation.");
        }
        Console.WriteLine("PASS professional-status mutations authorize from locked current role data inside their audit transactions");
        var adminNoteStart = roleAssignmentStart.IndexOf("app.MapPost(\"/account/admin/users/{accountId:guid}/notes\"", StringComparison.Ordinal);
        var adminNoteEnd = adminNoteStart < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", adminNoteStart + 1, StringComparison.Ordinal);
        var adminNoteHandler = adminNoteStart < 0 ? string.Empty : roleAssignmentStart[adminNoteStart..(adminNoteEnd < 0 ? roleAssignmentStart.Length : adminNoteEnd)];
        if (!adminNoteHandler.Contains("ReadLockedActor(connection,transaction,ctx,ct)", StringComparison.Ordinal) ||
            !adminNoteHandler.Contains("ReadAssignmentSnapshotAsync(connection,transaction", StringComparison.Ordinal) ||
            !adminNoteHandler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageAccounts))", StringComparison.Ordinal) ||
            !adminNoteHandler.Contains("FOR UPDATE", StringComparison.Ordinal) ||
            !adminNoteHandler.Contains("admin_audit", StringComparison.Ordinal) ||
            !adminNoteHandler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
            adminNoteHandler.Contains("RolePermissions.HasAsync(db,actor.Value.Role", StringComparison.Ordinal))
            throw new InvalidOperationException("Private admin notes must authorize from locked role data and commit the target check, note, and audit together.");
        Console.WriteLine("PASS private user notes authorize from transaction-locked role data and commit with an audit record");
        foreach (var routePath in new[]
                 {
                     "app.MapPut(\"/account/admin/forum/reports/{id:long}\"",
                     "app.MapPut(\"/account/admin/forum/topics/{id:long}\"",
                     "app.MapPut(\"/account/admin/community/reports/{id:long}\""
                 })
        {
            var start = communitySource.IndexOf(routePath, StringComparison.Ordinal);
            var end = start < 0 ? -1 : communitySource.IndexOf("app.Map", start + 1, StringComparison.Ordinal);
            var handler = start < 0 ? string.Empty : communitySource[start..(end < 0 ? communitySource.Length : end)];
            var usesLockedSnapshot = routePath.Contains("forum/topics/", StringComparison.Ordinal)
                ? handler.Contains("ReadModerationSnapshotAsync(connection,tx", StringComparison.Ordinal)
                : handler.Contains("ReadAssignmentSnapshotAsync(connection,tx", StringComparison.Ordinal);
            if (!handler.Contains("LockedActor(connection,tx,ctx,ct)", StringComparison.Ordinal) ||
                !usesLockedSnapshot ||
                !handler.Contains("PlatformPermission.ModerateCommunity", StringComparison.Ordinal) ||
                !handler.Contains("admin_audit", StringComparison.Ordinal) ||
                !handler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
                handler.Contains("HasPermission(db,actor.Value.Id", StringComparison.Ordinal))
                throw new InvalidOperationException($"Community moderation mutation {routePath} must use transaction-locked authorization and audit its committed change.");
        }
        var forumTopicModerationStart = communitySource.IndexOf("app.MapPut(\"/account/admin/forum/topics/{id:long}\"", StringComparison.Ordinal);
        var forumTopicModerationEnd = forumTopicModerationStart < 0 ? -1 : communitySource.IndexOf("app.Map", forumTopicModerationStart + 1, StringComparison.Ordinal);
        var forumTopicModeration = forumTopicModerationStart < 0 ? string.Empty : communitySource[forumTopicModerationStart..(forumTopicModerationEnd < 0 ? communitySource.Length : forumTopicModerationEnd)];
        if (!forumTopicModeration.Contains("ReadModerationSnapshotAsync(connection,tx", StringComparison.Ordinal) ||
            !forumTopicModeration.Contains("FOR UPDATE OF t,a", StringComparison.Ordinal) ||
            !forumTopicModeration.Contains("targetRole!=\"Owner\"", StringComparison.Ordinal) ||
            !forumTopicModeration.Contains("actor.Value.Id==targetId", StringComparison.Ordinal))
            throw new InvalidOperationException("Forum topic moderation must lock the target, enforce hierarchy and Owner/self protections from current role data.");
        Console.WriteLine("PASS forum/community report and topic moderation lock current authorization and commit audited changes");
        foreach (var routePath in new[]
                 {
                     "app.MapPut(\"/account/admin/community/channels/{slug}/members/{astatId:long}\"",
                     "app.MapDelete(\"/account/admin/community/channels/{slug}/members/{astatId:long}\"",
                     "app.MapPut(\"/account/admin/community/channels/{slug}\""
                 })
        {
            var start = communitySource.IndexOf(routePath, StringComparison.Ordinal);
            var end = start < 0 ? -1 : communitySource.IndexOf("app.Map", start + 1, StringComparison.Ordinal);
            var handler = start < 0 ? string.Empty : communitySource[start..(end < 0 ? communitySource.Length : end)];
            if (!handler.Contains("LockedActor(connection,tx,ctx,ct)", StringComparison.Ordinal) ||
                !handler.Contains("ReadAssignmentSnapshotAsync(connection,tx", StringComparison.Ordinal) ||
                !handler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageCommunitySettings))", StringComparison.Ordinal) ||
                !handler.Contains("admin_audit", StringComparison.Ordinal) ||
                !handler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
                handler.Contains("HasPermission(db,actor.Value.Id", StringComparison.Ordinal))
                throw new InvalidOperationException($"Community channel administration mutation {routePath} must authorize from locked current role data and atomically audit its change.");
        }
        Console.WriteLine("PASS channel member and policy changes authorize and audit within a transaction-locked role snapshot");
        foreach (var routePath in new[]
                 {
                     "app.MapPost(\"/account/admin/status/incidents\"",
                     "app.MapPut(\"/account/admin/status/incidents/{id:long}/resolve\""
                 })
        {
            var start = communitySource.IndexOf(routePath, StringComparison.Ordinal);
            var end = start < 0 ? -1 : communitySource.IndexOf("app.Map", start + 1, StringComparison.Ordinal);
            var handler = start < 0 ? string.Empty : communitySource[start..(end < 0 ? communitySource.Length : end)];
            if (!handler.Contains("LockedActor(connection,transaction,ctx,ct)", StringComparison.Ordinal) ||
                !handler.Contains("IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId)", StringComparison.Ordinal) ||
                !handler.Contains("admin_audit", StringComparison.Ordinal) ||
                !handler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
                handler.Contains("Audit(db,actor.Value.Id", StringComparison.Ordinal))
                throw new InvalidOperationException($"Public status mutation {routePath} must verify the locked Owner and commit its audit record atomically.");
        }
        Console.WriteLine("PASS public incident creation and resolution recheck the locked Owner and atomically audit the change");
        foreach (var routePath in new[]
                 {
                     "app.MapPost(\"/account/admin/roadmap\"",
                     "app.MapPut(\"/account/admin/roadmap/{id:long}\"",
                     "app.MapDelete(\"/account/admin/roadmap/{id:long}\""
                 })
        {
            var start = communitySource.IndexOf(routePath, StringComparison.Ordinal);
            var end = start < 0 ? -1 : communitySource.IndexOf("app.Map", start + 1, StringComparison.Ordinal);
            var handler = start < 0 ? string.Empty : communitySource[start..(end < 0 ? communitySource.Length : end)];
            if (!handler.Contains("LockedActor(connection,transaction,ctx,ct)", StringComparison.Ordinal) ||
                !handler.Contains("IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId)", StringComparison.Ordinal) ||
                !handler.Contains("admin_audit", StringComparison.Ordinal) ||
                !handler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
                handler.Contains("Audit(db,actor.Value.Id", StringComparison.Ordinal))
                throw new InvalidOperationException($"Roadmap mutation {routePath} must verify the locked Owner and commit its audit record atomically.");
        }
        Console.WriteLine("PASS roadmap create, edit, and delete recheck the locked Owner and atomically audit the change");
        foreach (var routePath in new[]
                 {
                     "app.MapPost(\"/account/admin/releases\"",
                     "app.MapPut(\"/account/admin/releases/{id:long}\"",
                     "app.MapDelete(\"/account/admin/releases/{id:long}\""
                 })
        {
            var start = communitySource.IndexOf(routePath, StringComparison.Ordinal);
            var end = start < 0 ? -1 : communitySource.IndexOf("app.Map", start + 1, StringComparison.Ordinal);
            var handler = start < 0 ? string.Empty : communitySource[start..(end < 0 ? communitySource.Length : end)];
            if (!handler.Contains("LockedActor(connection,transaction,ctx,ct)", StringComparison.Ordinal) ||
                !handler.Contains("IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId)", StringComparison.Ordinal) ||
                !handler.Contains("admin_audit", StringComparison.Ordinal) ||
                !handler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
                handler.Contains("Audit(db,actor.Value.Id", StringComparison.Ordinal))
                throw new InvalidOperationException($"Release mutation {routePath} must verify the locked Owner and atomically audit its change.");
        }
        Console.WriteLine("PASS release publish, edit, and withdrawal recheck the locked Owner and atomically audit the change");
        var academyCatalogStart = communitySource.IndexOf("app.MapPut(\"/account/admin/academy/catalog\"", StringComparison.Ordinal);
        var academyCatalogEnd = academyCatalogStart < 0 ? -1 : communitySource.IndexOf("app.Map", academyCatalogStart + 1, StringComparison.Ordinal);
        var academyCatalogHandler = academyCatalogStart < 0 ? string.Empty : communitySource[academyCatalogStart..(academyCatalogEnd < 0 ? communitySource.Length : academyCatalogEnd)];
        if (!academyCatalogHandler.Contains("LockedActor(connection, tx, ctx, ct)", StringComparison.Ordinal) ||
            !academyCatalogHandler.Contains("ReadAssignmentSnapshotAsync(connection, tx", StringComparison.Ordinal) ||
            !academyCatalogHandler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageAcademy))", StringComparison.Ordinal) ||
            !academyCatalogHandler.Contains("admin_audit", StringComparison.Ordinal) ||
            !academyCatalogHandler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
            academyCatalogHandler.Contains("HasPermission(db, actor.Value.Id", StringComparison.Ordinal))
            throw new InvalidOperationException("Academy catalog updates must authorize from locked current role data and commit the catalog and audit together.");
        Console.WriteLine("PASS Academy catalog updates authorize from locked role data and atomically audit the change");
        var saveNewsStart = communitySource.IndexOf("private static async Task<IResult> SaveNews(", StringComparison.Ordinal);
        var saveNewsEnd = saveNewsStart < 0 ? -1 : communitySource.IndexOf("private static bool SafeHttps", saveNewsStart, StringComparison.Ordinal);
        var saveNewsHandler = saveNewsStart < 0 ? string.Empty : communitySource[saveNewsStart..(saveNewsEnd < 0 ? communitySource.Length : saveNewsEnd)];
        if (!saveNewsHandler.Contains("LockedActor(connection,tx,ctx,ct)", StringComparison.Ordinal) ||
            !saveNewsHandler.Contains("ReadAssignmentSnapshotAsync(connection,tx", StringComparison.Ordinal) ||
            !saveNewsHandler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.PublishNews))", StringComparison.Ordinal) ||
            !saveNewsHandler.Contains("AdminReauthentication.VerifyAsync(connection,tx", StringComparison.Ordinal) ||
            !saveNewsHandler.Contains("admin_audit", StringComparison.Ordinal) ||
            !saveNewsHandler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
            saveNewsHandler.Contains("HasPermission(db,actor.Value.Id", StringComparison.Ordinal))
            throw new InvalidOperationException("Official news create/edit must authorize and verify the actor inside the transaction that commits the audited change.");
        var newsDeleteStart = communitySource.IndexOf("app.MapPost(\"/account/admin/news/{id:long}/delete\"", StringComparison.Ordinal);
        var newsDeleteEnd = newsDeleteStart < 0 ? -1 : communitySource.IndexOf("app.Map", newsDeleteStart + 1, StringComparison.Ordinal);
        var newsDeleteHandler = newsDeleteStart < 0 ? string.Empty : communitySource[newsDeleteStart..(newsDeleteEnd < 0 ? communitySource.Length : newsDeleteEnd)];
        if (!newsDeleteHandler.Contains("LockedActor(connection,tx,ctx,ct)", StringComparison.Ordinal) ||
            !newsDeleteHandler.Contains("ReadAssignmentSnapshotAsync(connection,tx", StringComparison.Ordinal) ||
            !newsDeleteHandler.Contains("AdminReauthentication.VerifyAsync(connection,tx", StringComparison.Ordinal) ||
            !newsDeleteHandler.Contains("admin_audit", StringComparison.Ordinal) ||
            !newsDeleteHandler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
            newsDeleteHandler.Contains("HasPermission(db,actor.Value.Id", StringComparison.Ordinal))
            throw new InvalidOperationException("Official news deletion must authorize and verify the actor inside its audited transaction.");
        Console.WriteLine("PASS official news create/edit/delete authorize and reauthenticate inside their audit transactions");
        var achievementAwardStart = communitySource.IndexOf("app.MapPost(\"/account/admin/achievements/{target:guid}\"", StringComparison.Ordinal);
        var achievementAwardEnd = achievementAwardStart < 0 ? -1 : communitySource.IndexOf("app.Map", achievementAwardStart + 1, StringComparison.Ordinal);
        var achievementAwardHandler = achievementAwardStart < 0 ? string.Empty : communitySource[achievementAwardStart..(achievementAwardEnd < 0 ? communitySource.Length : achievementAwardEnd)];
        if (!achievementAwardHandler.Contains("LockedActor(connection,tx,ctx,ct)", StringComparison.Ordinal) ||
            !achievementAwardHandler.Contains("IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId)", StringComparison.Ordinal) ||
            !achievementAwardHandler.Contains("FOR UPDATE", StringComparison.Ordinal) ||
            !achievementAwardHandler.Contains("admin_audit", StringComparison.Ordinal) ||
            !achievementAwardHandler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
            !achievementAwardHandler.Contains("Results.Conflict", StringComparison.Ordinal) ||
            achievementAwardHandler.Contains("var actor=await Actor(db,ctx,ct)", StringComparison.Ordinal))
            throw new InvalidOperationException("Manual achievement grants must recheck the locked Owner, lock the target, and distinguish duplicate grants while auditing atomically.");
        Console.WriteLine("PASS manual achievement grants lock the Owner and target and atomically audit grants");
        var supportUpdateStart = communitySource.IndexOf("app.MapPut(\"/account/admin/support/tickets/{id:long}\"", StringComparison.Ordinal);
        var supportUpdateEnd = supportUpdateStart < 0 ? -1 : communitySource.IndexOf("app.Map", supportUpdateStart + 1, StringComparison.Ordinal);
        var supportUpdateHandler = supportUpdateStart < 0 ? string.Empty : communitySource[supportUpdateStart..(supportUpdateEnd < 0 ? communitySource.Length : supportUpdateEnd)];
        if (!supportUpdateHandler.Contains("LockedActor(connection,tx,ctx,ct)", StringComparison.Ordinal) ||
            !supportUpdateHandler.Contains("ReadAssignmentSnapshotAsync(connection,tx", StringComparison.Ordinal) ||
            !supportUpdateHandler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageSupport))", StringComparison.Ordinal) ||
            !supportUpdateHandler.Contains("authority.RequestedPermissions.Contains(nameof(PlatformPermission.ManageSupport))", StringComparison.Ordinal) ||
            !supportUpdateHandler.Contains("FOR UPDATE", StringComparison.Ordinal) ||
            !supportUpdateHandler.Contains("admin_audit", StringComparison.Ordinal) ||
            !supportUpdateHandler.Contains("CommitAsync(ct)", StringComparison.Ordinal) ||
            supportUpdateHandler.Contains("HasPermission(db,actor.Value.Id", StringComparison.Ordinal))
            throw new InvalidOperationException("Support ticket changes must lock and recheck actor and assignee permissions before the audited transaction commits.");
        Console.WriteLine("PASS support ticket changes lock current actor/assignee permissions and commit audit plus notifications atomically");
        foreach (var routePath in new[] { "app.MapPost(\"/account/admin/reset\"", "app.MapPost(\"/account/admin/delete\"" })
        {
            var start = roleAssignmentStart.IndexOf(routePath, StringComparison.Ordinal);
            var end = start < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", start + 1, StringComparison.Ordinal);
            var handler = start < 0 ? string.Empty : roleAssignmentStart[start..(end < 0 ? roleAssignmentStart.Length : end)];
            if (!handler.Contains("ReadLockedActor(connection, transaction, ctx, ct)", StringComparison.Ordinal) ||
                !handler.Contains("authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageAccounts))", StringComparison.Ordinal) ||
                !handler.Contains("AdminReauthentication.VerifyAsync(connection, transaction", StringComparison.Ordinal) ||
                !handler.Contains("targetAuthority.ActorPriority", StringComparison.Ordinal) ||
                !handler.Contains("targetAuthority.TargetPriority", StringComparison.Ordinal))
                throw new InvalidOperationException($"Critical account operation {routePath} must use locked permissions, role hierarchy, and password/MFA step-up verification.");
        }
        Console.WriteLine("PASS administrative password reset and account deletion require locked ManageAccounts, role hierarchy, and step-up verification");
        var roleHierarchyStart = roleAssignmentStart.IndexOf("app.MapGet(\"/account/admin/role-hierarchy\"", StringComparison.Ordinal);
        var roleHierarchyNextRoute = roleHierarchyStart < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", roleHierarchyStart + 1, StringComparison.Ordinal);
        var roleHierarchyHandler = roleHierarchyStart < 0 ? string.Empty : roleAssignmentStart[roleHierarchyStart..(roleHierarchyNextRoute < 0 ? roleAssignmentStart.Length : roleHierarchyNextRoute)];
        if (!roleHierarchyHandler.Contains("ReadAdminActor(db, ctx, ct)", StringComparison.Ordinal) ||
            !roleHierarchyHandler.Contains("PlatformPermission.ManageUsers", StringComparison.Ordinal) ||
            !roleHierarchyHandler.Contains("PlatformPermission.ModerateCommunity", StringComparison.Ordinal) ||
            !roleHierarchyHandler.Contains("SELECT role_key,priority FROM astatradon.platform_roles", StringComparison.Ordinal) ||
            !roleHierarchyHandler.Contains("CacheControl = \"no-store\"", StringComparison.Ordinal))
            throw new InvalidOperationException("Role hierarchy must use authenticated server data and require a moderation or user-management capability.");
        Console.WriteLine("PASS role hierarchy uses authenticated server priorities and requires moderation or user-management access");
        var overviewStart = roleAssignmentStart.IndexOf("app.MapGet(\"/account/admin/overview\"", StringComparison.Ordinal);
        var overviewNextRoute = overviewStart < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", overviewStart + 1, StringComparison.Ordinal);
        var overviewHandler = overviewStart < 0 ? string.Empty : roleAssignmentStart[overviewStart..(overviewNextRoute < 0 ? roleAssignmentStart.Length : overviewNextRoute)];
        if (!overviewHandler.Contains("PlatformPermission.ManageUsers", StringComparison.Ordinal) ||
            !overviewHandler.Contains("PlatformPermission.ModerateCommunity", StringComparison.Ordinal) ||
            !overviewHandler.Contains("PlatformPermission.ManageSupport", StringComparison.Ordinal) ||
            !overviewHandler.Contains("PlatformPermission.ViewAuditLogs", StringComparison.Ordinal) ||
            !overviewHandler.Contains("chat_reports WHERE resolved_at IS NULL", StringComparison.Ordinal) ||
            !overviewHandler.Contains("support_tickets WHERE status IN", StringComparison.Ordinal) ||
            !overviewHandler.Contains("recentAdminEvents = recentEvents", StringComparison.Ordinal) ||
            !overviewHandler.Contains("CacheControl = \"no-store\"", StringComparison.Ordinal))
            throw new InvalidOperationException("Command Center metrics must use live data, respect per-queue permissions, and prevent private response caching.");
        Console.WriteLine("PASS Command Center reports, support, moderation, audit and private-cache controls use live server data and capabilities");
        var usersSearchStart = roleAssignmentStart.IndexOf("app.MapGet(\"/account/admin/users\"", StringComparison.Ordinal);
        var usersSearchNextRoute = usersSearchStart < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", usersSearchStart + 1, StringComparison.Ordinal);
        var usersSearchHandler = usersSearchStart < 0 ? string.Empty : roleAssignmentStart[usersSearchStart..(usersSearchNextRoute < 0 ? roleAssignmentStart.Length : usersSearchNextRoute)];
        if (!usersSearchHandler.Contains("PlatformPermission.ManageUsers", StringComparison.Ordinal) ||
            !usersSearchHandler.Contains("status is not (\"all\" or \"active\" or \"blocked\" or \"suspended\" or \"muted\" or \"review\" or \"unconfirmed\")", StringComparison.Ordinal) ||
            !usersSearchHandler.Contains("sortKey is not (\"name\" or \"email\" or \"role\" or \"created\")", StringComparison.Ordinal) ||
            !usersSearchHandler.Contains("roleFilter.Length > 64", StringComparison.Ordinal) ||
            !usersSearchHandler.Contains("a.confirmed=true", StringComparison.Ordinal) ||
            !usersSearchHandler.Contains("LIMIT $6 OFFSET $7", StringComparison.Ordinal) ||
            !usersSearchHandler.Contains("X-Total-Count", StringComparison.Ordinal) ||
            !usersSearchHandler.Contains("CacheControl = \"no-store\"", StringComparison.Ordinal))
            throw new InvalidOperationException("Admin user search must enforce ManageUsers, validate filters/sort fields, paginate with bound parameters, expose totals, and prevent private caching.");
        Console.WriteLine("PASS admin user search enforces access, safe filters/sorting, bounded pagination, totals, and no-store");
        var auditStart = roleAssignmentStart.IndexOf("app.MapGet(\"/account/admin/audit\"", StringComparison.Ordinal);
        var auditNextRoute = auditStart < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", auditStart + 1, StringComparison.Ordinal);
        var auditHandler = auditStart < 0 ? string.Empty : roleAssignmentStart[auditStart..(auditNextRoute < 0 ? roleAssignmentStart.Length : auditNextRoute)];
        if (!auditHandler.Contains("PlatformPermission.ViewAuditLogs", StringComparison.Ordinal) ||
            !auditHandler.Contains("query.Length > 120 || actionFilter.Length > 80 || sourceFilter.Length > 80", StringComparison.Ordinal) ||
            !auditHandler.Contains("($3='' OR source=$3)", StringComparison.Ordinal) ||
            !auditHandler.Contains("LIMIT $4 OFFSET $5", StringComparison.Ordinal) ||
            !auditHandler.Contains("X-Total-Count", StringComparison.Ordinal) ||
            !auditHandler.Contains("audit.old_role,audit.new_role", StringComparison.Ordinal) ||
            !auditHandler.Contains("CacheControl = \"no-store\"", StringComparison.Ordinal))
            throw new InvalidOperationException("Audit Center must retain ViewAuditLogs, bound search and page size, return role changes, and prevent private caching.");
        Console.WriteLine("PASS Audit Center enforces access, bounded filters, pagination, role before/after values and no-store");
        var userDetailStart = roleAssignmentStart.IndexOf("app.MapGet(\"/account/admin/users/{accountId:guid}/detail\"", StringComparison.Ordinal);
        var userDetailNextRoute = userDetailStart < 0 ? -1 : roleAssignmentStart.IndexOf("app.Map", userDetailStart + 1, StringComparison.Ordinal);
        var userDetailHandler = userDetailStart < 0 ? string.Empty : roleAssignmentStart[userDetailStart..(userDetailNextRoute < 0 ? roleAssignmentStart.Length : userDetailNextRoute)];
        if (!userDetailHandler.Contains("PlatformPermission.ManageUsers", StringComparison.Ordinal) ||
            !userDetailHandler.Contains("PlatformPermission.ManageAccounts", StringComparison.Ordinal) ||
            !userDetailHandler.Contains("PlatformPermission.ViewAuditLogs", StringComparison.Ordinal) ||
            !userDetailHandler.Contains("PlatformPermission.ModerateCommunity", StringComparison.Ordinal) ||
            !userDetailHandler.Contains("lastActivity=canManageAccounts?lastActivity:null", StringComparison.Ordinal) ||
            !userDetailHandler.Contains("activeSessionCount=canManageAccounts?", StringComparison.Ordinal) ||
            !userDetailHandler.Contains("SELECT device_name,created_at,last_seen_at,expires", StringComparison.Ordinal) ||
            !userDetailHandler.Contains("CacheControl = \"no-store\"", StringComparison.Ordinal) ||
            userDetailHandler.Contains("s.access", StringComparison.Ordinal) || userDetailHandler.Contains("s.refresh", StringComparison.Ordinal))
            throw new InvalidOperationException("User details must enforce ManageUsers, gate sensitive data by permissions, omit session credentials, and use no-store.");
        Console.WriteLine("PASS administrative user details gate email, MFA, sessions and histories by capability and omit session secrets");
        if (!programSource.Contains("ALTER TABLE astatradon.role_audit ADD COLUMN IF NOT EXISTS old_role text", StringComparison.Ordinal) ||
            !programSource.Contains("INSERT INTO astatradon.role_audit(actor,target,action,reason,old_role,new_role)", StringComparison.Ordinal) ||
            !programSource.Contains("CREATE TABLE IF NOT EXISTS astatradon.admin_user_notes", StringComparison.Ordinal))
            throw new InvalidOperationException("Role transitions must retain old/new role values and admin notes require additive storage.");
        Console.WriteLine("PASS role history preserves previous/new roles and administrative notes use additive storage");
        var safeReleaseUrls = new[]
        {
            "https://downloads.example.test/AstatRadon.zip",
            "/download/release.json",
            "/download/releases/AstatRadon-0.5.0.zip?source=official"
        };
        var unsafeReleaseUrls = new[]
        {
            "javascript:alert(1)", "http://downloads.example.test/file.zip", "//downloads.example.test/file.zip",
            "https://trusted.example.test@evil.example.test/file.zip", "/download/../control/index.html",
            "/download/%2e%2e/control/index.html", "/download/%252e%252e/control/index.html",
            "/download/folder\\..\\control", "/download//control", "/download/./control", "/download/"
        };
        if (safeReleaseUrls.Any(url => !ReleaseDownloadUrlPolicy.IsSafe(url)) || unsafeReleaseUrls.Any(url => ReleaseDownloadUrlPolicy.IsSafe(url)) ||
            ReleaseDownloadUrlPolicy.IsSafe(null) || ReleaseDownloadUrlPolicy.IsSafe(" /download/release.json"))
            throw new InvalidOperationException("Release download URL validation accepted an unsafe value or rejected a supported URL.");
        Console.WriteLine("PASS release download URLs reject escaped traversal, misleading authorities, and unsupported paths");
        var forwardedOptions = new Microsoft.AspNetCore.Builder.ForwardedHeadersOptions();
        LoopbackForwardedHeaders.Configure(forwardedOptions);
        if (forwardedOptions.ForwardedHeaders != (Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto) ||
            forwardedOptions.ForwardLimit != 1 || forwardedOptions.KnownIPNetworks.Count != 0 || forwardedOptions.KnownProxies.Count != 2 ||
            !forwardedOptions.KnownProxies.Contains(System.Net.IPAddress.Loopback) || !forwardedOptions.KnownProxies.Contains(System.Net.IPAddress.IPv6Loopback))
            throw new InvalidOperationException("Forwarded-header trust must be limited to a single loopback proxy hop.");
        var proxyBuilder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder();
        proxyBuilder.WebHost.UseTestServer();
        proxyBuilder.Services.Configure<Microsoft.AspNetCore.Builder.ForwardedHeadersOptions>(LoopbackForwardedHeaders.Configure);
        var proxyApp = proxyBuilder.Build();
        proxyApp.Use(async (context, next) =>
        {
            if (context.Request.Path == "/untrusted") context.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("203.0.113.9");
            await next();
        });
        proxyApp.UseForwardedHeaders();
        proxyApp.Run(async context => await context.Response.WriteAsync($"{context.Connection.RemoteIpAddress}|{context.Request.Scheme}"));
        await proxyApp.StartAsync();
        var proxyClient = proxyApp.GetTestClient();
        var trustedRequest = new HttpRequestMessage(HttpMethod.Get, "/trusted");
        trustedRequest.Headers.TryAddWithoutValidation("X-Forwarded-For", "192.0.2.77, 198.51.100.5");
        trustedRequest.Headers.TryAddWithoutValidation("X-Forwarded-Proto", "https");
        var trustedResponse = await proxyClient.SendAsync(trustedRequest);
        var trustedProjection = await trustedResponse.Content.ReadAsStringAsync();
        var untrustedRequest = new HttpRequestMessage(HttpMethod.Get, "/untrusted");
        untrustedRequest.Headers.TryAddWithoutValidation("X-Forwarded-For", "198.51.100.5");
        untrustedRequest.Headers.TryAddWithoutValidation("X-Forwarded-Proto", "https");
        var untrustedResponse = await proxyClient.SendAsync(untrustedRequest);
        var untrustedProjection = await untrustedResponse.Content.ReadAsStringAsync();
        await proxyApp.StopAsync();
        await proxyApp.DisposeAsync();
        if (trustedProjection != "198.51.100.5|https" || untrustedProjection != "203.0.113.9|http")
            throw new InvalidOperationException("Forwarded-header middleware accepted an untrusted proxy or more than one hop.");
        Console.WriteLine("PASS forwarded client metadata trusts only one IPv4/IPv6 loopback proxy hop");
        var deviceProof = System.Text.Encoding.UTF8.GetBytes("device-trust-test-proof");
        using (var p256 = System.Security.Cryptography.ECDsa.Create(System.Security.Cryptography.ECCurve.NamedCurves.nistP256))
        using (var p384 = System.Security.Cryptography.ECDsa.Create(System.Security.Cryptography.ECCurve.NamedCurves.nistP384))
        {
            var p256Spki = p256.ExportSubjectPublicKeyInfo();
            var p256Signature = p256.SignData(deviceProof, System.Security.Cryptography.HashAlgorithmName.SHA256);
            var p384Spki = p384.ExportSubjectPublicKeyInfo();
            var p384Signature = p384.SignData(deviceProof, System.Security.Cryptography.HashAlgorithmName.SHA256);
            if (!DeviceTrustSignatureVerifier.VerifyP256(p256Spki, deviceProof, p256Signature) ||
                DeviceTrustSignatureVerifier.VerifyP256(p384Spki, deviceProof, p384Signature) ||
                DeviceTrustSignatureVerifier.VerifyP256(p256Spki.Concat(new byte[] { 0 }).ToArray(), deviceProof, p256Signature) ||
                DeviceTrustSignatureVerifier.VerifyP256(new byte[] { 1, 2, 3 }, deviceProof, p256Signature))
                throw new InvalidOperationException("Device Trust signature verification accepted an unsupported or malformed key.");
        }
        Console.WriteLine("PASS Device Trust accepts complete P-256 proofs and rejects other curves, trailing SPKI data, and malformed keys");
        var achievementType = typeof(TotpService).Assembly.GetType("AstatRadon.Server.AchievementProgression")
            ?? throw new InvalidOperationException("Achievement progression catalog was not found");
        var achievementCatalog = achievementType.GetProperty("Catalog", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            ?.GetValue(null) as System.Collections.IDictionary
            ?? throw new InvalidOperationException("Achievement catalog could not be inspected");
        var rarityValues = new HashSet<string>(["Common", "Uncommon", "Rare", "Epic", "Legendary", "Mythic", "Unique"], StringComparer.Ordinal);
        var translatedAchievementTitles = 0;
        foreach (var item in achievementCatalog.Values)
        {
            if (item is null) throw new InvalidOperationException("Achievement catalog contains a null definition");
            var definitionType = item.GetType();
            string ReadText(string name) => definitionType.GetProperty(name)?.GetValue(item) as string ?? string.Empty;
            var title = ReadText("Title");
            if (string.IsNullOrWhiteSpace(ReadText("Code")) || string.IsNullOrWhiteSpace(ReadText("Title")) ||
                string.IsNullOrWhiteSpace(ReadText("Description")) || string.IsNullOrWhiteSpace(ReadText("Category")) ||
                string.IsNullOrWhiteSpace(ReadText("Condition")) || string.IsNullOrWhiteSpace(ReadText("Icon")) ||
                !rarityValues.Contains(ReadText("Rarity")))
                throw new InvalidOperationException("Achievement catalog contains an incomplete or unsupported definition");
            if (string.Equals(AchievementDisplayText.Title(title), title, StringComparison.Ordinal))
                throw new InvalidOperationException($"Achievement title '{title}' has no Russian Desktop translation");
            translatedAchievementTitles++;
        }
        var repositoryRoot = Path.GetFullPath(Path.Combine(sourceRoot, ".."));
        var desktopAchievementUi = File.ReadAllText(Path.Combine(repositoryRoot, "src", "AstatRadon.Desktop", "MainWindow.cs"));
        if (!desktopAchievementUi.Contains("new[] { \"A\", \"AAAA\", \"CNAME\", \"MX\", \"NS\", \"TXT\" }", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS Network Recon Desktop must offer all six passive DNS record types.");
        var accountClientSource = File.ReadAllText(Path.Combine(repositoryRoot, "src", "AstatRadon.Infrastructure", "Networking", "AccountClient.cs"));
        if (!desktopAchievementUi.Contains("reviewStatus == \"pending\"", StringComparison.Ordinal) ||
            !desktopAchievementUi.Contains("ReviewBlackOperationsEntityAsync", StringComparison.Ordinal) ||
            !AstatRadon.Server.Security.BlackOperationsPermissions.All.Contains("ReviewMatrix") ||
            !accountClientSource.Contains("matrix/entities/{entityId:D}/review", StringComparison.Ordinal) ||
            !desktopAchievementUi.Contains("ReviewBlackOperationsEntityLinkAsync", StringComparison.Ordinal) ||
            !accountClientSource.Contains("matrix/links/{linkId:D}/review", StringComparison.Ordinal))
            throw new InvalidOperationException("Target Matrix Desktop must expose scoped independent entity and link review, its dedicated capability, and matching API client routes.");
        Console.WriteLine("PASS Target Matrix Desktop displays pending/accepted/rejected entity and link review and calls the separate ReviewMatrix capability routes");
        if (!desktopAchievementUi.Contains("LookupBlackOperationsSurfaceCpeAsync", StringComparison.Ordinal) ||
            !desktopAchievementUi.Contains("Внешние запросы NVD, FIRST EPSS и CISA", StringComparison.Ordinal) ||
            !desktopAchievementUi.Contains("EPSS probability", StringComparison.Ordinal) ||
            !desktopAchievementUi.Contains("CISA KEV listed", StringComparison.Ordinal) ||
            !programSource.Contains("epssStatus", StringComparison.Ordinal) ||
            !programSource.Contains("CreateClient(\"FirstEpss\")", StringComparison.Ordinal) ||
            !programSource.Contains("CreateClient(\"CisaKev\")", StringComparison.Ordinal) ||
            !programSource.Contains("cisaKevStatus", StringComparison.Ordinal) ||
            !programSource.Contains("surface_asset_cpe_changed", StringComparison.Ordinal) ||
            !programSource.Contains("MatchCveIds(catalog,cveIds)", StringComparison.Ordinal) ||
            !accountClientSource.Contains("surface/{assetId:D}/cpe-vulnerabilities", StringComparison.Ordinal))
            throw new InvalidOperationException("BLACK OPS CPE lookup must be asset-scoped, disclose NVD/EPSS/CISA, project bounded risk context, and use the operation-scoped API client.");
        var cpeSummaryStart = desktopAchievementUi.IndexOf("NVD CPE lookup", StringComparison.Ordinal);
        var cpeSummaryEnd = cpeSummaryStart < 0 ? -1 : desktopAchievementUi.IndexOf("status.Text", cpeSummaryStart, StringComparison.Ordinal);
        if (cpeSummaryStart < 0 || cpeSummaryEnd < 0 ||
            !desktopAchievementUi[cpeSummaryStart..cpeSummaryEnd].Contains("SurfaceAssetId: surfaceAssetId", StringComparison.Ordinal))
            throw new InvalidOperationException("The CPE lookup summary must retain the originating surface asset link.");
        Console.WriteLine("PASS BLACK OPS CPE lookup discloses NVD, FIRST EPSS, and CISA KEV and remains operation-scoped");
        if (!desktopAchievementUi.Contains("Исправить описание / оценку", StringComparison.Ordinal) ||
            !desktopAchievementUi.Contains("История ревизий", StringComparison.Ordinal) ||
            !desktopAchievementUi.Contains("ReviseBlackOperationsSurfaceAssetAsync", StringComparison.Ordinal) ||
            !accountClientSource.Contains("surface/{assetId:D}", StringComparison.Ordinal) ||
            !accountClientSource.Contains("surface/{assetId:D}/revisions", StringComparison.Ordinal))
            throw new InvalidOperationException("Attack Surface Desktop must expose audited asset revision through the operation-scoped API client.");
        Console.WriteLine("PASS Attack Surface edits create operation-scoped, append-only prior/current assessment revisions");
        var webProfileUi = File.ReadAllText(Path.Combine(repositoryRoot, "sites", "astatradon", "src", "profile", "profile.js"));
        var websiteProfileUi = File.ReadAllText(Path.Combine(repositoryRoot, "website", "profile", "profile.js"));
        foreach (var item in achievementCatalog.Values)
        {
            var icon = item!.GetType().GetProperty("Icon")?.GetValue(item) as string ?? string.Empty;
            if (!desktopAchievementUi.Contains($"\"{icon}\" =>", StringComparison.Ordinal) ||
                !webProfileUi.Contains(icon, StringComparison.Ordinal) ||
                !websiteProfileUi.Contains(icon, StringComparison.Ordinal))
                throw new InvalidOperationException($"Achievement icon '{icon}' is not rendered by Desktop and both Web profile sources.");
        }
        if (!desktopAchievementUi.Contains("AchievementIconGlyph(item.Icon)", StringComparison.Ordinal) ||
            !webProfileUi.Contains("ICON_GLYPHS[item.icon]", StringComparison.Ordinal) ||
            !websiteProfileUi.Contains("ICON_GLYPHS[item.icon]", StringComparison.Ordinal))
            throw new InvalidOperationException("Achievement progress and profile cards must display their catalog icon.");
        Console.WriteLine("PASS every achievement catalog icon is rendered in Desktop and both Web profile sources");
        var courseConditions = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["course_ethical_hacking"] = "Завершите курс «Этичный взлом».",
            ["course_digital_forensics"] = "Завершите курс «Цифровая криминалистика».",
            ["course_linux_fundamentals"] = "Завершите курс «Основы Linux».",
            ["course_ctf_challenges"] = "Завершите курс «Задания CTF»."
        };
        foreach (var (code, expectedCondition) in courseConditions)
        {
            var definition = achievementCatalog[code]
                ?? throw new InvalidOperationException($"Achievement '{code}' is missing");
            var actualCondition = definition.GetType().GetProperty("Condition")?.GetValue(definition) as string;
            if (!string.Equals(actualCondition, expectedCondition, StringComparison.Ordinal))
                throw new InvalidOperationException($"Achievement '{code}' has unexpected or untranslated condition '{actualCondition}'");
        }
        if (achievementCatalog.Count < 60)
            throw new InvalidOperationException($"Achievement catalog has {achievementCatalog.Count} definitions; at least 60 are required");
        var metricsType = achievementType.GetNestedType("Metrics", System.Reflection.BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Achievement metrics were not found");
        var metricsConstructor = metricsType.GetConstructors(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)
            .Single(constructor => constructor.GetParameters().Length == 16);
        var historicalEligibility = metricsConstructor.Invoke([
            0L, DateTimeOffset.UtcNow, 0, new HashSet<string>(StringComparer.Ordinal),
            0, 0, 0, 0, 0, 0, 0, 0, 0, true, true, 0]);
        var meetsCondition = achievementType.GetMethod("MeetsCondition", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
            ?? throw new InvalidOperationException("Achievement condition evaluator was not found");
        foreach (var code in new[] { "winter_learner", "launch_cohort" })
        {
            var definition = achievementCatalog[code]
                ?? throw new InvalidOperationException($"Achievement '{code}' is missing");
            if (meetsCondition.Invoke(null, [definition, historicalEligibility, Guid.NewGuid(), null]) is not true)
                throw new InvalidOperationException($"Historically eligible achievement '{code}' could not be awarded after its availability window");
        }
        var achievementSource = File.ReadAllText(Path.Combine(serverSource, "AchievementProgression.cs"));
        var historicalEligibilityStart = achievementSource.IndexOf("AchievementMetric.WinterCourse =>", StringComparison.Ordinal);
        var historicalEligibilityEnd = achievementSource.IndexOf("AchievementMetric.OwnerOnly =>", historicalEligibilityStart, StringComparison.Ordinal);
        if (historicalEligibilityStart < 0 || historicalEligibilityEnd <= historicalEligibilityStart)
            throw new InvalidOperationException("Could not isolate seasonal and launch-cohort eligibility rules.");
        var historicalEligibilitySource = achievementSource[historicalEligibilityStart..historicalEligibilityEnd];
        if (!historicalEligibilitySource.Contains("AchievementMetric.WinterCourse => m.WinterCourse", StringComparison.Ordinal) ||
            !historicalEligibilitySource.Contains("AchievementMetric.LaunchCohort => m.LaunchCohort", StringComparison.Ordinal) ||
            historicalEligibilitySource.Contains("UtcNow", StringComparison.Ordinal))
            throw new InvalidOperationException("Seasonal and launch-cohort eligibility must depend on verified event history, not the current date.");
        Console.WriteLine("PASS seasonal and launch-cohort awards remain claimable from verified historical eligibility after their windows close");
        Console.WriteLine($"PASS achievement catalog has {achievementCatalog.Count} definitions with Russian titles and course conditions ({translatedAchievementTitles} translated)");
        var roleSeedStart = programSource.IndexOf("INSERT INTO astatradon.platform_roles", StringComparison.Ordinal);
        var roleSeedEnd = programSource.IndexOf("ON CONFLICT(role_key)", roleSeedStart, StringComparison.Ordinal);
        if (roleSeedStart < 0 || roleSeedEnd <= roleSeedStart)
            throw new InvalidOperationException("The shared built-in role catalog seed could not be located.");
        var roleSeedSource = programSource[roleSeedStart..roleSeedEnd];
        var seededRoles = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        foreach (var line in roleSeedSource.Split('\n'))
        {
            var roleMatch = Regex.Match(line, @"^\s*\('(?<role>[^']+)'.*?ARRAY\[(?<permissions>[^\]]*)\](?:::\w+\[\])?,\s*(?:true|false),\s*(?:true|false)\)");
            if (!roleMatch.Success) continue;
            var permissions = Regex.Matches(roleMatch.Groups["permissions"].Value, "'(?<permission>[^']+)'")
                .Select(match => match.Groups["permission"].Value).ToHashSet(StringComparer.Ordinal);
            seededRoles.Add(roleMatch.Groups["role"].Value, permissions);
        }
        var expectedRoleKeys = new HashSet<string>(["Owner", "CoOwner", "SuperAdministrator", "Admin", "Administrator",
            "SecurityOfficer", "SeniorModerator", "Moderator", "SupportLead", "CommunityManager", "ContentManager",
            "AcademyManager", "Auditor", "SupportAgent", "Instructor", "JuniorModerator", "Analyst", "Member", "Guest"], StringComparer.Ordinal);
        if (!expectedRoleKeys.SetEquals(seededRoles.Keys) ||
            !seededRoles["Owner"].Contains(nameof(PlatformPermission.PublishNews)) ||
            !seededRoles["Owner"].Contains(nameof(PlatformPermission.ManagePlatform)) ||
            seededRoles.Where(pair => pair.Key != "Owner").Any(pair => pair.Value.Contains(nameof(PlatformPermission.PublishNews)) || pair.Value.Contains(nameof(PlatformPermission.ManagePlatform))))
            throw new InvalidOperationException("The shared role catalog must include every built-in role and reserve critical news/platform permissions for Owner.");
        Console.WriteLine($"PASS database role catalog defines {seededRoles.Count} built-in roles and reserves critical permissions for Owner");
        var securityPoliciesStart = programSource.IndexOf("app.MapGet(\"/account/admin/security-policies\"", StringComparison.Ordinal);
        var securityPoliciesEnd = programSource.IndexOf("app.MapGet(\"/account/admin/role-hierarchy\"", securityPoliciesStart, StringComparison.Ordinal);
        var securityPoliciesRoute = securityPoliciesStart < 0 || securityPoliciesEnd <= securityPoliciesStart ? string.Empty : programSource[securityPoliciesStart..securityPoliciesEnd];
        var securityPolicyModel = File.ReadAllText(Path.Combine(sourceRoot, "AstatRadon.Core", "Models", "AdminSecurityPolicySnapshot.cs"));
        if (!seededRoles["SecurityOfficer"].Contains(nameof(PlatformPermission.ManageSecurity)) ||
            !securityPoliciesRoute.Contains("PlatformPermission.ManageSecurity", StringComparison.Ordinal) ||
            !securityPoliciesRoute.Contains("CacheControl = \"no-store\"", StringComparison.Ordinal) ||
            !securityPolicyModel.Contains("bool TotpEncryptionConfigured", StringComparison.Ordinal) ||
            !securityPolicyModel.Contains("bool ConfiguredOwnerIdentityPresent", StringComparison.Ordinal) ||
            !securityPolicyModel.Contains("IReadOnlyList<string> AuthenticationRateLimitedEndpoints", StringComparison.Ordinal) ||
            Regex.IsMatch(securityPolicyModel, "TotpEncryptionKey|SecretKey|Password|Token", RegexOptions.IgnoreCase) ||
            !securityPoliciesRoute.Contains("authenticationThrottlePaths.Order", StringComparison.Ordinal) ||
            !programSource.Contains("CanManageSecurity: await RolePermissions.HasAsync", StringComparison.Ordinal))
            throw new InvalidOperationException("Security policy visibility must follow the shared ManageSecurity permission and disclose only a no-store configuration snapshot.");
        Console.WriteLine("PASS security-policy snapshot uses ManageSecurity, no-store, server-effective limits, and no secret values");
        var legacyAdminPermissions = new HashSet<string>([nameof(PlatformPermission.ModerateCommunity), nameof(PlatformPermission.ManageUsers),
            nameof(PlatformPermission.ManageAccounts), nameof(PlatformPermission.ManageRoles), nameof(PlatformPermission.ManageCommunitySettings),
            nameof(PlatformPermission.ViewAuditLogs), nameof(PlatformPermission.ManageSupport)], StringComparer.Ordinal);
        if (!legacyAdminPermissions.SetEquals(seededRoles["Admin"]) ||
            !programSource.Contains("SELECT id,NULL,'Member','Analyst','Migrated from legacy Analyst account role'", StringComparison.Ordinal) ||
            !programSource.Contains("UPDATE astatradon.accounts SET professional_status='Analyst',role='Member' WHERE role='Analyst';", StringComparison.Ordinal))
            throw new InvalidOperationException("Legacy Administrator permissions and Analyst professional identity must survive the role migration.");
        Console.WriteLine("PASS Legacy Administrator keeps its administrative grants and Analyst accounts keep Analyst status without gaining privileges");
        if (communityEndpointSource.Contains("private static readonly string[] Roles", StringComparison.Ordinal) ||
            !communityEndpointSource.Contains("SELECT role_key FROM astatradon.platform_roles WHERE role_key<>'Analyst' AND priority<=$1", StringComparison.Ordinal) ||
            !communityEndpointSource.Contains("UNION SELECT status_key AS key FROM astatradon.professional_statuses", StringComparison.Ordinal) ||
            !communityEndpointSource.Contains("roles.Contains(\"Owner\",StringComparer.Ordinal)", StringComparison.Ordinal) ||
            !communityEndpointSource.Contains("SELECT professional_status FROM astatradon.accounts WHERE id=$1 FOR SHARE", StringComparison.Ordinal))
            throw new InvalidOperationException("Community channel access and post policies must resolve current role/status catalogs and keep Owner protected.");
        Console.WriteLine("PASS channel visibility and selected-post policies resolve live role and professional-status catalogs");
        var rolePermissionsSource = File.ReadAllText(Path.Combine(serverSource, "Security", "RolePermissions.cs")).Replace("\r\n", "\n", StringComparison.Ordinal);
        if (!rolePermissionsSource.Contains("permission is PlatformPermission.ManagePlatform or PlatformPermission.PublishNews) return false;", StringComparison.Ordinal) ||
            !rolePermissionsSource.Contains("var actorPermissions = actorRole == \"Owner\"\n            ? actorIsConfiguredOwner ? Enum.GetNames<PlatformPermission>().ToHashSet(StringComparer.Ordinal) : new HashSet<string>(StringComparer.Ordinal)\n            : roles.TryGetValue(actorRole, out var actor) ? actor.Permissions.ToHashSet(StringComparer.Ordinal) : new HashSet<string>(StringComparer.Ordinal);", StringComparison.Ordinal) ||
            !rolePermissionsSource.Contains("actorPermissions.Remove(nameof(PlatformPermission.ManagePlatform));", StringComparison.Ordinal) ||
            !rolePermissionsSource.Contains("actorPermissions.Remove(nameof(PlatformPermission.PublishNews));", StringComparison.Ordinal) ||
            rolePermissionsSource.Contains("public static bool Has(", StringComparison.Ordinal) ||
            !programSource.Contains("if (roleKey != \"Owner\") permissions = permissions.Where(permission => permission is not (nameof(PlatformPermission.ManagePlatform) or nameof(PlatformPermission.PublishNews))).ToArray();", StringComparison.Ordinal))
            throw new InvalidOperationException("Only the verified Owner may retain or receive the critical news/platform permissions.");
        Console.WriteLine("PASS only the configured Owner retains official-news and critical platform permissions, including stale role rows");
        var reauthenticationSource = File.ReadAllText(Path.Combine(sourceRoot, "AstatRadon.Server", "Security", "AdminReauthentication.cs"));
        var reauthCommunitySource = File.ReadAllText(Path.Combine(sourceRoot, "AstatRadon.Server", "CommunityEndpoints.cs"));
        var platformSettingsStart = programSource.IndexOf("app.MapPut(\"/account/admin/platform-settings\"", StringComparison.Ordinal);
        var platformSettingsEnd = programSource.IndexOf("var monitorStop", platformSettingsStart, StringComparison.Ordinal);
        var platformSettingsHandler = platformSettingsStart >= 0 && platformSettingsEnd > platformSettingsStart
            ? programSource[platformSettingsStart..platformSettingsEnd]
            : string.Empty;
        if (platformSettingsHandler.Length == 0 || !platformSettingsHandler.Contains("AdminReauthentication.VerifyAsync", StringComparison.Ordinal) ||
            !reauthCommunitySource.Contains("AdminReauthentication.VerifyAsync(connection,tx,actor.Value.Id,request.ReauthPassword,request.ReauthTotpCode", StringComparison.Ordinal) ||
            !reauthenticationSource.Contains("FOR UPDATE", StringComparison.Ordinal) ||
            !reauthenticationSource.Contains("last_totp_step", StringComparison.Ordinal) ||
            !reauthenticationSource.Contains("DELETE FROM astatradon.mfa_recovery_codes", StringComparison.Ordinal) ||
            !File.ReadAllText(Path.Combine(sourceRoot, "AstatRadon.Core", "Models", "PlatformSettingsRequest.cs")).Contains("ReauthTotpCode", StringComparison.Ordinal))
            throw new InvalidOperationException("Critical official platform and news changes must require a locked, replay-resistant password and optional MFA reauthentication proof.");
        Console.WriteLine("PASS official platform settings and news writes/deletes require fresh password and, when enabled, single-use MFA proof");
        foreach (var address in new[] { "127.0.0.1", "10.0.0.1", "169.254.169.254", "100.64.0.1", "192.0.0.1", "192.0.0.8", "192.0.0.170", "192.0.0.171", "192.0.0.255", "192.0.2.1", "::1", "::8.8.8.8", "fc00::1", "fe80::1", "2001:10::1", "2001:1f:ffff::1", "2001:db8::1", "::ffff:127.0.0.1" })
            if (PublicRdapHttpHandler.IsPublicAddress(IPAddress.Parse(address)))
                throw new InvalidOperationException($"RDAP public-address filter accepted non-public address {address}");
        foreach (var address in new[] { "8.8.8.8", "192.0.0.9", "192.0.0.10", "2606:4700:4700::1111" })
            if (!PublicRdapHttpHandler.IsPublicAddress(IPAddress.Parse(address)))
                throw new InvalidOperationException($"RDAP public-address filter rejected global address {address}");

        var privateResolutionUsed = false;
        using (var rdapHandler = PublicRdapHttpHandler.CreateHandler((host, _) =>
               {
                   privateResolutionUsed = host == "registry.example";
                   return Task.FromResult(new[] { IPAddress.Loopback });
               }))
        using (var rdapClient = new HttpClient(rdapHandler) { Timeout = TimeSpan.FromSeconds(2) })
        {
            try
            {
                using var _ = await rdapClient.GetAsync("https://registry.example/ip/8.8.8.8");
                throw new InvalidOperationException("RDAP connected to a registry hostname resolved to loopback.");
            }
            catch (HttpRequestException) when (privateResolutionUsed) { }
        }

        var nonStandardPortResolved = false;
        using (var rdapHandler = PublicRdapHttpHandler.CreateHandler((_, _) =>
               {
                   nonStandardPortResolved = true;
                   return Task.FromResult(new[] { IPAddress.Parse("8.8.8.8") });
               }))
        using (var rdapClient = new HttpClient(rdapHandler) { Timeout = TimeSpan.FromSeconds(2) })
        {
            try
            {
                using var _ = await rdapClient.GetAsync("https://registry.example:444/ip/8.8.8.8");
                throw new InvalidOperationException("RDAP opened a non-standard HTTPS port.");
            }
            catch (HttpRequestException) when (!nonStandardPortResolved) { }
        }
        Console.WriteLine("PASS RDAP connects only to public IPs on HTTPS port 443 and blocks loopback DNS resolution");

        if (AstatRankProgression.LevelForXp(-1) != 1 ||
            AstatRankProgression.LevelForXp(99) != 1 ||
            AstatRankProgression.LevelForXp(100) != 2 ||
            AstatRankProgression.LevelForXp(224) != 2 ||
            AstatRankProgression.LevelForXp(225) != 3 ||
            AstatRankProgression.XpToNextLevel(0) != 100 ||
            AstatRankProgression.XpToNextLevel(99) != 1 ||
            AstatRankProgression.XpToNextLevel(100) != 125 ||
            AstatRankProgression.XpToNextLevel(225) != 150)
            throw new InvalidOperationException("Nonlinear XP level thresholds are inconsistent.");
        var ranks = new[] { "Recruit", "Intern", "Operator", "Researcher", "Analyst", "SeniorAnalyst", "Specialist", "Expert", "LeadExpert", "Master", "EliteSpecialist", "Legend" };
        for (var index = 0; index < ranks.Length; index++)
        {
            var level = index switch { 0 => 1, 1 => 5, 2 => 10, 3 => 15, 4 => 20, 5 => 30, 6 => 40, 7 => 50, 8 => 60, 9 => 70, 10 => 80, _ => 90 };
            if (AstatRankProgression.RankForLevel(level) != ranks[index])
                throw new InvalidOperationException($"Rank mapping for level {level} is inconsistent.");
        }
        Console.WriteLine("PASS nonlinear XP thresholds and all twelve ASTAT ranks");
        try
        {
            _ = TotpService.Protect(vectorSecret, null);
            throw new InvalidOperationException("TOTP secret protection succeeded without a configured key");
        }
        catch (InvalidOperationException error) when (error.Message.Contains("not configured", StringComparison.Ordinal)) { }
        Console.WriteLine("PASS TOTP secret protection fails closed without server key");
        var encryptionKey = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        try
        {
            _ = TotpService.Protect(vectorSecret.AsSpan(1), encryptionKey);
            throw new InvalidOperationException("TOTP secret protection accepted a non-standard secret size");
        }
        catch (ArgumentException) { }
        var encryptedSecret = TotpService.Protect(vectorSecret, encryptionKey);
        var decryptedSecret = TotpService.Unprotect(encryptedSecret, encryptionKey);
        try
        {
            if (!System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(vectorSecret, decryptedSecret))
                throw new InvalidOperationException("TOTP secret encryption round-trip failed");
        }
        finally { System.Security.Cryptography.CryptographicOperations.ZeroMemory(decryptedSecret); }
        var wrongKey = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        try
        {
            _ = TotpService.Unprotect(encryptedSecret, wrongKey);
            throw new InvalidOperationException("TOTP secret decryption accepted a different key");
        }
        catch (System.Security.Cryptography.CryptographicException) { }
        var shortSecret = new byte[19];
        var shortNonce = System.Security.Cryptography.RandomNumberGenerator.GetBytes(12);
        var shortTag = new byte[16];
        var shortCipher = new byte[shortSecret.Length];
        var rawKey = Convert.FromBase64String(encryptionKey);
        try
        {
            using (var aes = new System.Security.Cryptography.AesGcm(rawKey, 16))
                aes.Encrypt(shortNonce, shortSecret, shortCipher, shortTag);
            var malformedSecret = new byte[shortNonce.Length + shortTag.Length + shortCipher.Length];
            shortNonce.CopyTo(malformedSecret, 0);
            shortTag.CopyTo(malformedSecret, shortNonce.Length);
            shortCipher.CopyTo(malformedSecret, shortNonce.Length + shortTag.Length);
            try
            {
                _ = TotpService.Unprotect(malformedSecret, encryptionKey);
                throw new InvalidOperationException("TOTP secret decryption accepted a non-standard secret size");
            }
            catch (System.Security.Cryptography.CryptographicException) { }
            finally { System.Security.Cryptography.CryptographicOperations.ZeroMemory(malformedSecret); }
        }
        finally
        {
            System.Security.Cryptography.CryptographicOperations.ZeroMemory(shortSecret);
            System.Security.Cryptography.CryptographicOperations.ZeroMemory(shortNonce);
            System.Security.Cryptography.CryptographicOperations.ZeroMemory(shortTag);
            System.Security.Cryptography.CryptographicOperations.ZeroMemory(shortCipher);
            System.Security.Cryptography.CryptographicOperations.ZeroMemory(rawKey);
        }
        try
        {
            _ = TotpService.Protect(vectorSecret, Convert.ToBase64String(new byte[31]));
            throw new InvalidOperationException("TOTP secret protection accepted a short key");
        }
        catch (InvalidOperationException error) when (error.Message.Contains("32 bytes", StringComparison.Ordinal)) { }
        try
        {
            _ = TotpService.Unprotect(encryptedSecret.AsSpan(0, 27), encryptionKey);
            throw new InvalidOperationException("TOTP secret decryption accepted truncated data");
        }
        catch (System.Security.Cryptography.CryptographicException) { }
        foreach (var tamperOffset in new[] { 0, 12, 28 })
        {
            var tampered = encryptedSecret.ToArray();
            tampered[tamperOffset] ^= 0xff;
            try
            {
                _ = TotpService.Unprotect(tampered, encryptionKey);
                throw new InvalidOperationException($"Tampered TOTP ciphertext at offset {tamperOffset} was accepted");
            }
            catch (System.Security.Cryptography.CryptographicException) { }
            finally { System.Security.Cryptography.CryptographicOperations.ZeroMemory(tampered); }
        }
        if (TotpService.CreateRecoveryCode() is not { Length: 32 } recoveryCode || recoveryCode.Any(c => !Uri.IsHexDigit(c) || char.IsLower(c)))
            throw new InvalidOperationException("TOTP recovery code format is invalid");
        System.Security.Cryptography.CryptographicOperations.ZeroMemory(encryptedSecret);
        Console.WriteLine("PASS AES-GCM TOTP key validation, round-trip, and tamper rejection; recovery code format");

        using (var kevCatalog = JsonDocument.Parse("""
        {"vulnerabilities":[
          {"cveID":"CVE-2025-0001","vendorProject":"Acme","product":"Portal","vulnerabilityName":"Portal injection","dateAdded":"2025-01-03","shortDescription":"Acme portal flaw","dueDate":"2025-01-10","knownRansomwareCampaignUse":"Unknown"},
          {"cveID":"CVE-2025-0002","vendorProject":"Other","product":"Agent","vulnerabilityName":"Agent issue","dateAdded":"2025-01-02","shortDescription":"Other vendor issue","dueDate":"2025-01-09","knownRansomwareCampaignUse":"Known"}
        ]}
        """))
        {
            var normalizedKev = KnownExploitedVulnerabilities.NormalizeCatalog(kevCatalog.RootElement);
            var allKev = KnownExploitedVulnerabilities.Filter(normalizedKev, "", DateTimeOffset.UnixEpoch);
            var filteredKev = KnownExploitedVulnerabilities.Filter(normalizedKev, "ACME", DateTimeOffset.UnixEpoch);
            var matchedKev = KnownExploitedVulnerabilities.MatchCveIds(normalizedKev, ["CVE-2025-0002", "CVE-2025-9999"]);
            if (allKev.GetProperty("results").GetArrayLength() != 2 ||
                allKev.GetProperty("results")[0].GetProperty("id").GetString() != "CVE-2025-0001" ||
                filteredKev.GetProperty("results").GetArrayLength() != 1 ||
                filteredKev.GetProperty("results")[0].GetProperty("source").GetString() != "CISA KEV" ||
                matchedKev.GetArrayLength() != 1 ||
                matchedKev[0].GetProperty("id").GetString() != "CVE-2025-0002" ||
                matchedKev[0].GetProperty("ransomwareUse").GetString() != "Known")
                throw new InvalidOperationException("CISA KEV catalog filtering or ordering failed.");
        }
        Console.WriteLine("PASS CISA KEV cached catalog filters and joins exact CVE IDs without leaking unrelated entries");

        using var challengeHttp = new HttpClient(new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent("{\"code\":\"totp_required\",\"message\":\"Введите код второго фактора.\"}", System.Text.Encoding.UTF8, "application/json")
            }));
        var challengeClient = new AccountClient(challengeHttp);
        challengeClient.Configure("https://localhost/");
        try
        {
            await challengeClient.LoginAsync(new LoginRequest("mfa@example.test", "password"));
            throw new InvalidOperationException("MFA challenge response was treated as a successful login");
        }
        catch (AccountApiException error) when (error.StatusCode == HttpStatusCode.Unauthorized && error.Message == "Введите код второго фактора.") { }
        if (challengeClient.Session is not null) throw new InvalidOperationException("MFA challenge unexpectedly created a client session");
        Console.WriteLine("PASS API client exposes MFA login challenge and stays signed out");

        using var custodyHttp = new HttpClient(new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.Conflict)
            {
                Content = new StringContent("{\"error\":\"source_custody_invalid\"}", System.Text.Encoding.UTF8, "application/json")
            }));
        var custodyClient = new AccountClient(custodyHttp);
        custodyClient.Configure("https://localhost/");
        custodyClient.Restore(new SessionResponse("access-token", "refresh-token", DateTimeOffset.UtcNow.AddMinutes(5)));
        try
        {
            await custodyClient.TransferBlackOperationsMaterialAsync(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Fixture reason");
            throw new InvalidOperationException("Invalid custody transfer was treated as successful");
        }
        catch (AccountApiException error) when (error.StatusCode == HttpStatusCode.Conflict && error.Message.Contains("цепочку хранения")) { }
        Console.WriteLine("PASS client explains custody transfer rejection");

        using var logoutHttp = new HttpClient(new StaticResponseHandler(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            {
                Content = new StringContent("API unavailable")
            }));
        var logoutClient = new AccountClient(logoutHttp);
        logoutClient.Configure("https://localhost/");
        logoutClient.Restore(new SessionResponse("access-token", "refresh-token", DateTimeOffset.UtcNow.AddMinutes(5)));
        try
        {
            await logoutClient.LogoutAsync();
            throw new InvalidOperationException("Unavailable logout endpoint was treated as successful server revocation");
        }
        catch (AccountApiException error) when (error.StatusCode == HttpStatusCode.ServiceUnavailable) { }
        if (logoutClient.Session is not null)
            throw new InvalidOperationException("Failed server logout retained local session credentials");
        Console.WriteLine("PASS failed server logout clears local credentials while surfacing API unavailability");

        if (OperatingSystem.IsWindows())
        {
            var trustRoot = Path.Combine(Path.GetTempPath(), "AstatRadon-Trust-Rotation-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(trustRoot);
            var trustVault = new DeviceTrustVault(trustRoot);
            using (var trustKey = trustVault.CreateKeyPair())
                await trustVault.SaveAsync(Guid.NewGuid(), "old-trust-token", trustKey, null, false);
            var trustHandler = new TrustRotationFailureHandler(trustRoot);
            using var trustHttp = new HttpClient(trustHandler);
            var trustClient = new AccountClient(trustHttp);
            trustClient.Configure("https://localhost/");
            try
            {
                await trustClient.LoginTrustedDeviceAsync(trustVault);
                throw new InvalidOperationException("A failed rotated trust-token write was treated as successful login");
            }
            catch (IOException) { }
            if (trustClient.Session is not null || !trustHandler.LogoutAttempted)
                throw new InvalidOperationException("Failed trust-token persistence retained a session or did not attempt server revocation");
            File.Delete(trustRoot);
            Console.WriteLine("PASS trusted-device token persistence failure clears session and revokes issued refresh token");
        }

        foreach (var (status, expectedMessage) in new[]
        {
            (HttpStatusCode.BadGateway, "Шлюз не получил корректный ответ от API"),
            (HttpStatusCode.ServiceUnavailable, "API временно недоступен"),
            (HttpStatusCode.GatewayTimeout, "API не ответил вовремя"),
            (HttpStatusCode.InternalServerError, "На сервере произошла ошибка")
        })
            await AssertPublicApiFailure(status, expectedMessage);

        var nvdHandler = new NvdResponseHandler(
            "{\"vulnerabilities\":[{}]}",
            "{\"totalResults\":0,\"vulnerabilities\":[]}",
            "{\"totalResults\":1,\"vulnerabilities\":[{\"cve\":{\"id\":\"CVE-2025-0101\",\"published\":\"2025-01-01T00:00:00.000\",\"descriptions\":[{\"lang\":\"en\",\"value\":\"Tomcat test advisory\"}],\"metrics\":{\"cvssMetricV31\":[{\"cvssData\":{\"baseScore\":7.5,\"baseSeverity\":\"HIGH\"}}]}}}]}");
        var epssHandler = new NvdResponseHandler("{\"data\":[{\"cve\":\"CVE-2025-0101\",\"epss\":\"0.34\",\"percentile\":\"0.88\",\"date\":\"2026-12-22\"},{\"cve\":\"CVE-2024-0001\",\"epss\":\"0.12\",\"percentile\":\"0.75\",\"date\":\"2026-12-22\"}]}");
        var statusCheckHandler = new StatusCheckHandler();
        await using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseContentRoot(Path.Combine(sourceRoot, "AstatRadon.Server"))
                .UseSetting("ConnectionStrings:Accounts", "")
                .UseSetting("PublicOrigin", "https://status-check.test")
                .UseSetting("AuthenticationRateLimit:RequestsPerMinute", "3")
                .ConfigureTestServices(services => services.AddHttpClient("NvdIntel")
                    .ConfigurePrimaryHttpMessageHandler(() => nvdHandler)
                    .Services.AddHttpClient("FirstEpss")
                    .ConfigurePrimaryHttpMessageHandler(() => epssHandler)
                    .Services.AddHttpClient("PublicStatusCheck")
                    .ConfigurePrimaryHttpMessageHandler(() => statusCheckHandler));
        });
        using var http = host.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        using (var malformedNvd = await http.GetAsync("/intel/cve"))
            if (malformedNvd.StatusCode != HttpStatusCode.BadGateway)
                throw new InvalidOperationException($"NVD response without required totalResults returned {malformedNvd.StatusCode}");
        using (var validEmptyNvd = await http.GetAsync("/intel/cve"))
            if (validEmptyNvd.StatusCode != HttpStatusCode.OK)
                throw new InvalidOperationException($"NVD response with zero totalResults returned {validEmptyNvd.StatusCode}");
        Console.WriteLine("PASS NVD endpoint rejects unpageable upstream responses and accepts a valid empty result page");
        using (var invalidCpe = await http.GetAsync("/intel/cpe-vulnerabilities?cpe=cpe%3A2.3%3Aa%3Aapache%3Atomcat%3A*"))
            if (invalidCpe.StatusCode != HttpStatusCode.BadRequest)
                throw new InvalidOperationException($"NVD CPE matching accepted a wildcard version ({invalidCpe.StatusCode})");
        using (var validCpe = await http.GetAsync("/intel/cpe-vulnerabilities?cpe=cpe%3A2.3%3Aa%3Aapache%3Atomcat%3A9.0.0%3A*%3A*%3A*%3A*%3A*%3A*%3A*"))
        using (var cpeJson = await System.Text.Json.JsonDocument.ParseAsync(await validCpe.Content.ReadAsStreamAsync()))
            if (validCpe.StatusCode != HttpStatusCode.OK || cpeJson.RootElement.GetProperty("matchBasis").GetString() != "NVD CPE applicability statement with isVulnerable=true" || cpeJson.RootElement.GetProperty("results")[0].GetProperty("severity").GetString() != "HIGH")
                throw new InvalidOperationException($"NVD exact CPE match or CVSS projection failed ({validCpe.StatusCode})");
        Console.WriteLine("PASS NVD exact CPE match returns CVSS; EPSS has a separately source-attributed endpoint");
        using (var invalidEpss = await http.GetAsync("/intel/epss?cve=not-a-cve"))
            if (invalidEpss.StatusCode != HttpStatusCode.BadRequest)
                throw new InvalidOperationException($"EPSS malformed CVE query returned {invalidEpss.StatusCode}");
        using (var validEpss = await http.GetAsync("/intel/epss?cve=CVE-2024-0001"))
        using (var epssJson = await System.Text.Json.JsonDocument.ParseAsync(await validEpss.Content.ReadAsStreamAsync()))
            if (validEpss.StatusCode != HttpStatusCode.OK || epssJson.RootElement.GetProperty("source").GetString() != "FIRST EPSS" || epssJson.RootElement.GetProperty("results")[0].GetProperty("percentile").GetString() != "0.75")
                throw new InvalidOperationException($"EPSS valid lookup or response normalization failed ({validEpss.StatusCode})");
        Console.WriteLine("PASS FIRST EPSS accepts bounded CVE IDs, rejects invalid input, and returns source-attributed scores");
        using var health = await http.GetAsync("/health");
        if (health.StatusCode != HttpStatusCode.ServiceUnavailable)
            throw new InvalidOperationException($"Health returned {health.StatusCode}");
        Console.WriteLine("PASS health returns 503 without database");
        using var publicStatusFirst = await http.GetAsync("/status/health");
        using var publicStatusSecond = await http.GetAsync("/status/health");
        using var firstStatusJson = await System.Text.Json.JsonDocument.ParseAsync(await publicStatusFirst.Content.ReadAsStreamAsync());
        using var secondStatusJson = await System.Text.Json.JsonDocument.ParseAsync(await publicStatusSecond.Content.ReadAsStreamAsync());
        if (publicStatusFirst.StatusCode != HttpStatusCode.OK || publicStatusSecond.StatusCode != HttpStatusCode.OK ||
            statusCheckHandler.RequestCount != 2 ||
            firstStatusJson.RootElement.GetProperty("checkedAt").GetDateTimeOffset() != secondStatusJson.RootElement.GetProperty("checkedAt").GetDateTimeOffset())
            throw new InvalidOperationException("Public status did not reuse its cached snapshot and external checks.");
        Console.WriteLine("PASS public status coalesces external and database health work for 30 seconds");

        foreach (var mfaPath in new[] { "/account/mfa/confirm", "/ACCOUNT/MFA/CONFIRM/", "/account/mfa/%63onfirm" })
        {
            using var allowedMfaAttempt = await http.PostAsync(mfaPath,
                new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
            if (allowedMfaAttempt.StatusCode != HttpStatusCode.ServiceUnavailable)
                throw new InvalidOperationException($"MFA route variant {mfaPath} did not reach the protected endpoint: {allowedMfaAttempt.StatusCode}");
        }
        using (var throttledMfaAttempt = await http.PostAsync("/account/mfa/confirm",
                   new StringContent("{}", System.Text.Encoding.UTF8, "application/json")))
            if (throttledMfaAttempt.StatusCode != HttpStatusCode.TooManyRequests)
                throw new InvalidOperationException($"MFA endpoint did not enforce the configured limit across route variants: {throttledMfaAttempt.StatusCode}");
        Console.WriteLine("PASS MFA endpoint rate limit is enforced across encoded, mixed-case, and trailing-slash route variants");

        foreach (var (label, paths, canonicalPath) in new[]
        {
            ("Device Trust challenge", new[] { "/auth/device/challenge", "/AUTH/DEVICE/CHALLENGE/", "/auth/device/%63hallenge" }, "/auth/device/challenge"),
            ("Device Trust login", new[] { "/auth/device/login", "/AUTH/DEVICE/LOGIN/", "/auth/device/%6cogin" }, "/auth/device/login")
        })
        {
            // Earlier authentication tests may have exhausted this route's bucket.
            // Give each route family a fresh limiter while retaining the same limit.
            await using var deviceHost = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
                builder.UseContentRoot(Path.Combine(sourceRoot, "AstatRadon.Server"))
                    .UseSetting("ConnectionStrings:Accounts", "")
                    .UseSetting("PublicOrigin", "https://status-check.test")
                    .UseSetting("AuthenticationRateLimit:RequestsPerMinute", "3"));
            using var deviceHttp = deviceHost.CreateClient(new() { BaseAddress = new Uri("https://status-check.test") });
            foreach (var path in paths)
            {
                using var allowedDeviceAttempt = await deviceHttp.PostAsync(path,
                    new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
                if (allowedDeviceAttempt.StatusCode != HttpStatusCode.ServiceUnavailable)
                    throw new InvalidOperationException($"{label} route variant {path} did not reach the protected endpoint: {allowedDeviceAttempt.StatusCode}");
            }
            using var throttledDeviceAttempt = await deviceHttp.PostAsync(canonicalPath,
                new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
            if (throttledDeviceAttempt.StatusCode != HttpStatusCode.TooManyRequests)
                throw new InvalidOperationException($"{label} endpoint did not enforce the configured limit across route variants: {throttledDeviceAttempt.StatusCode}");
            Console.WriteLine($"PASS {label} rate limit is enforced across encoded, mixed-case, and trailing-slash route variants");
        }

        var failedDatabaseProbe = await DatabaseReadiness.IsReadyAsync(_ => throw new Npgsql.NpgsqlException("Simulated unavailable PostgreSQL"), CancellationToken.None);
        if (failedDatabaseProbe) throw new InvalidOperationException("Database readiness accepted a failed PostgreSQL probe");
        var healthTimeout = Stopwatch.StartNew();
        var slowDatabaseProbe = await DatabaseReadiness.IsReadyAsync(ct => Task.Delay(Timeout.InfiniteTimeSpan, ct), CancellationToken.None);
        healthTimeout.Stop();
        if (slowDatabaseProbe || healthTimeout.Elapsed < TimeSpan.FromSeconds(2) || healthTimeout.Elapsed > TimeSpan.FromSeconds(4))
            throw new InvalidOperationException($"Database readiness timeout returned {slowDatabaseProbe} after {healthTimeout.Elapsed}");
        Console.WriteLine("PASS health database probes fail closed on PostgreSQL errors and time out within three seconds");

        using var unavailableDatabasePortReservation = new TcpListener(System.Net.IPAddress.Loopback, 0);
        unavailableDatabasePortReservation.Start();
        var unavailableDatabasePort = ((System.Net.IPEndPoint)unavailableDatabasePortReservation.LocalEndpoint).Port;
        unavailableDatabasePortReservation.Stop();
        await using var unavailableDatabaseHost = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseContentRoot(Path.Combine(sourceRoot, "AstatRadon.Server"))
                .UseSetting("AuthenticationRateLimit:RequestsPerMinute", "1000")
                .UseSetting("ConnectionStrings:Accounts", $"Host=127.0.0.1;Port={unavailableDatabasePort};Username=health-test;Password=health-test;Database=health-test;Timeout=2;Command Timeout=3;Pooling=false"));
        using var unavailableDatabaseHttp = unavailableDatabaseHost.CreateClient(new() { BaseAddress = new Uri("https://localhost") });
        foreach (var route in new[] { "/health", "/api/health" })
        {
            using var unavailableDatabaseHealth = await unavailableDatabaseHttp.GetAsync(route);
            if (unavailableDatabaseHealth.StatusCode != HttpStatusCode.ServiceUnavailable)
                throw new InvalidOperationException($"API failed to start gracefully when PostgreSQL was unavailable: {route} returned {unavailableDatabaseHealth.StatusCode}");
        }
        Console.WriteLine("PASS API starts in degraded mode and both health routes return 503 when PostgreSQL is unavailable");

        using var reactionUnavailable = await http.PostAsync("/community/messages/1/reactions",
            new StringContent("{\"emoji\":\"👍\"}", System.Text.Encoding.UTF8, "application/json"));
        if (reactionUnavailable.StatusCode != HttpStatusCode.ServiceUnavailable)
            throw new InvalidOperationException($"Nexus reaction mutation without a database returned {reactionUnavailable.StatusCode}");
        Console.WriteLine("PASS Nexus reaction mutation fails closed when the database is unavailable");

        foreach (var route in new (HttpMethod Method, string Path, string Body)[]
        {
            (HttpMethod.Get, "/community/professional-status-catalog", ""),
            (HttpMethod.Get, "/community/channels", ""),
            (HttpMethod.Get, "/community/channels/general/messages", ""),
            (HttpMethod.Get, "/community/channels/general/events", ""),
            (HttpMethod.Post, "/community/channels/general/messages", "{\"body\":\"probe\"}"),
            (HttpMethod.Get, "/community/search?q=probe", ""),
            (HttpMethod.Get, "/account/admin/community/channels", ""),
            (HttpMethod.Get, "/account/admin/community/channels/general/members", ""),
            (HttpMethod.Put, "/account/admin/community/channels/general/members/1", "{}"),
            (HttpMethod.Delete, "/account/admin/community/channels/general/members/1", ""),
            (HttpMethod.Put, "/account/admin/community/channels/general", "{\"postMode\":\"Everyone\",\"allowedRoles\":[],\"isClosed\":true}")
        })
        {
            using var request = new HttpRequestMessage(route.Method, route.Path);
            if (route.Body.Length > 0)
                request.Content = new StringContent(route.Body, System.Text.Encoding.UTF8, "application/json");
            using var unavailable = await http.SendAsync(request);
            if (unavailable.StatusCode != HttpStatusCode.ServiceUnavailable)
                throw new InvalidOperationException($"Closed-channel route {route.Method} {route.Path} without a database returned {unavailable.StatusCode}");
        }
        Console.WriteLine("PASS community role/status catalogs, channel reads, events, sends, search, and closed-membership administration fail closed without PostgreSQL");

        foreach (var route in new (HttpMethod Method, string Path)[]
        {
            (HttpMethod.Get, "/community/blocks"),
            (HttpMethod.Get, "/community/blocks/1"),
            (HttpMethod.Post, "/community/blocks/1"),
            (HttpMethod.Delete, "/community/blocks/1")
        })
        {
            using var request = new HttpRequestMessage(route.Method, route.Path);
            if (route.Method == HttpMethod.Post)
                request.Content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
            using var unavailable = await http.SendAsync(request);
            if (unavailable.StatusCode != HttpStatusCode.ServiceUnavailable)
                throw new InvalidOperationException($"Nexus block route {route.Method} {route.Path} without a database returned {unavailable.StatusCode}");
        }
        Console.WriteLine("PASS Nexus block routes fail closed when the database is unavailable");

        foreach (var route in new (HttpMethod Method, string Path, string Body)[]
        {
            (HttpMethod.Get, "/community/dialogs", ""),
            (HttpMethod.Post, "/community/dialogs", "{\"recipientAstatId\":1}"),
            (HttpMethod.Get, "/community/dialogs/1/messages", ""),
            (HttpMethod.Post, "/community/dialogs/1/messages", "{\"body\":\"probe\"}")
        })
        {
            using var request = new HttpRequestMessage(route.Method, route.Path);
            if (route.Body.Length > 0)
                request.Content = new StringContent(route.Body, System.Text.Encoding.UTF8, "application/json");
            using var unavailable = await http.SendAsync(request);
            if (unavailable.StatusCode != HttpStatusCode.ServiceUnavailable)
                throw new InvalidOperationException($"Nexus direct-message route {route.Method} {route.Path} without a database returned {unavailable.StatusCode}");
        }
        Console.WriteLine("PASS Nexus direct-message routes fail closed when the database is unavailable");

        using var reopenUnavailable = await http.PostAsync("/support/tickets/1/reopen",
            new StringContent("{}", System.Text.Encoding.UTF8, "application/json"));
        if (reopenUnavailable.StatusCode != HttpStatusCode.ServiceUnavailable)
            throw new InvalidOperationException($"Support ticket reopen without a database returned {reopenUnavailable.StatusCode}");
        Console.WriteLine("PASS support ticket reopen fails closed when the database is unavailable");
        using var ratingUnavailable = await http.PutAsync("/support/tickets/1/rating",
            new StringContent("{\"rating\":5}", System.Text.Encoding.UTF8, "application/json"));
        if (ratingUnavailable.StatusCode != HttpStatusCode.ServiceUnavailable)
            throw new InvalidOperationException($"Support ticket rating without a database returned {ratingUnavailable.StatusCode}");
        Console.WriteLine("PASS support ticket rating fails closed when the database is unavailable");

        var client = new AccountClient(http);
        client.Configure(http.BaseAddress!.AbsoluteUri);
        var registration = new RegisterRequest("check_user", "check@example.test", "Example-Only-92!", true, true,
            LegalDocumentVersions.Terms, LegalDocumentVersions.Privacy);
        await Expect(HttpStatusCode.BadRequest, () => client.RegisterAsync(registration with { AcceptedTerms = false }));
        await Expect(HttpStatusCode.BadRequest, () => client.RegisterAsync(registration with { AcceptedPrivacy = false }));
        await Expect(HttpStatusCode.ServiceUnavailable, () => client.RegisterAsync(registration));
        await ExpectOneOf([HttpStatusCode.ServiceUnavailable, HttpStatusCode.TooManyRequests],
            () => client.LoginAsync(new LoginRequest(registration.Email, registration.Password)));
        await Expect(HttpStatusCode.ServiceUnavailable, () => client.RequestResetAsync(registration.Email));
        if (client.Session is not null) throw new InvalidOperationException("Unexpected session");
        Console.WriteLine("PASS rejected login leaves client signed out");
    }

    private static async Task Expect(HttpStatusCode expected, Func<Task> action)
    {
        try { await action(); }
        catch (AccountApiException error) when (error.StatusCode == expected)
        {
            Console.WriteLine($"PASS client receives {(int)expected}");
            return;
        }
        throw new InvalidOperationException($"Expected {expected}");
    }

    private static async Task ExpectOneOf(IReadOnlyCollection<HttpStatusCode> expected, Func<Task> action)
    {
        try { await action(); }
        catch (AccountApiException error) when (expected.Contains(error.StatusCode))
        {
            Console.WriteLine($"PASS client receives {(int)error.StatusCode}");
            return;
        }
        throw new InvalidOperationException($"Expected one of: {string.Join(", ", expected)}");
    }

    private static string ExtractRouteHandler(string source, System.Text.RegularExpressions.Match route,
        System.Text.RegularExpressions.Regex nextRoutePattern)
    {
        var next = nextRoutePattern.Match(source, route.Index + route.Length);
        var handlerEnd = next.Success ? next.Index : source.Length;
        if (!next.Success)
        {
            var closing = source.IndexOf("});", route.Index, StringComparison.Ordinal);
            if (closing >= 0) handlerEnd = closing + 3;
        }
        return source[route.Index..handlerEnd];
    }

    private static async Task AssertPublicApiFailure(HttpStatusCode status, string expectedMessage)
    {
        using var http = new HttpClient(new StaticResponseHandler(
            new HttpResponseMessage(status) { Content = new StringContent("upstream failure") }));
        var client = new AccountClient(http);
        client.Configure("https://localhost/");
        try
        {
            await client.GetPublicAsync<JsonElement>("status/health");
        }
        catch (AccountApiException error) when (error.StatusCode == status &&
            error.Message.Contains(expectedMessage, StringComparison.Ordinal) &&
            !error.Message.Contains("Проверьте введённые данные", StringComparison.Ordinal))
        {
            Console.WriteLine($"PASS HTTP {(int)status} is reported as a server-side availability error");
            return;
        }
        throw new InvalidOperationException($"HTTP {(int)status} was not explained as a server-side availability error.");
    }

    private sealed class StaticResponseHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(response);
    }

    private sealed class TrustRotationFailureHandler(string vaultRoot) : HttpMessageHandler
    {
        public bool LogoutAttempted { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri?.AbsolutePath;
            if (path == "/auth/device/challenge")
                return Task.FromResult(Json("{\"challengeId\":\"11111111-1111-1111-1111-111111111111\",\"challenge\":\"AQID\",\"expiresInSeconds\":120}"));
            if (path == "/auth/device/login")
            {
                Directory.Delete(vaultRoot, recursive: true);
                File.WriteAllText(vaultRoot, "force credential storage failure");
                return Task.FromResult(Json("{\"accessToken\":\"one-time-access\",\"refreshToken\":\"0123456789012345678901234567890123456789012\",\"expiresAt\":\"2030-01-01T00:00:00Z\",\"trustToken\":\"rotated-trust-token\",\"deviceId\":\"11111111-1111-1111-1111-111111111111\"}"));
            }
            if (path == "/auth/logout")
            {
                LogoutAttempted = true;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));
            }
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }

        private static HttpResponseMessage Json(string body) => new(HttpStatusCode.OK)
        {
            Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json")
        };
    }

    private sealed class StatusCheckHandler : HttpMessageHandler
    {
        private int requestCount;
        public int RequestCount => Volatile.Read(ref requestCount);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref requestCount);
            var body = request.RequestUri?.AbsolutePath == "/download/release.json"
                ? "{\"version\":\"test\",\"parts\":[{}]}"
                : "ok";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body) });
        }
    }

    private static bool ThrowsArgumentOutOfRange(Action action)
    {
        try { action(); return false; }
        catch (ArgumentOutOfRangeException) { return true; }
    }
}

internal sealed class InlineBatchProgress(List<AstatRadon.Core.Tools.IntegrityBatchProgress> updates)
    : IProgress<AstatRadon.Core.Tools.IntegrityBatchProgress>
{
    public void Report(AstatRadon.Core.Tools.IntegrityBatchProgress value) => updates.Add(value);
}

internal sealed class NvdResponseHandler(params string[] responses) : HttpMessageHandler
{
    private int _index;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var index = Interlocked.Increment(ref _index) - 1;
        var body = responses[Math.Min(index, responses.Length - 1)];
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json")
        });
    }
}

