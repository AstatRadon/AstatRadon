namespace AstatRadon.Core.Models;

public sealed record BlackOperationsPermission(string Key, string Label);

public static class BlackOperationsPermissionCatalog
{
    public static IReadOnlyList<BlackOperationsPermission> Entries { get; } = Array.AsReadOnly(
        new BlackOperationsPermission[]
        {
            new("ViewOperations", "Просмотр операций и истории"),
            new("ManageOperations", "Создание и управление операциями"),
            new("ManageMembers", "Назначение участников"),
            new("ReadMaterials", "Чтение материалов"),
            new("SubmitMaterials", "Передача материалов"),
            new("ReviewMaterials", "Проверка материалов"),
            new("ReadMatrix", "Просмотр матрицы сущностей"),
            new("EditMatrix", "Изменение матрицы сущностей"),
            new("ReviewMatrix", "Независимая проверка сущностей и связей"),
            new("ReadSurface", "Просмотр поверхности атаки"),
            new("EditSurface", "Изменение поверхности атаки"),
            new("ReadTasks", "Просмотр задач"),
            new("ManageTasks", "Создание и назначение задач"),
            new("UpdateAssignedTasks", "Изменение статуса назначенной задачи"),
            new("ManageApprovals", "Запрос и обработка согласований"),
            new("UseTools", "Использование инструментов"),
            new("Communicate", "Обмен сообщениями внутри операций")
        });
}
