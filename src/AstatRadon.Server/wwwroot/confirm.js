const token = location.hash.slice(1);
history.replaceState(null, "", location.pathname);
const button = document.querySelector("button");
const message = document.querySelector("p");
button.addEventListener("click", async () => {
  button.disabled = true;
  try {
    const response = await fetch("/auth/confirm", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ token, code: document.getElementById("code").value })
    });
    message.textContent = response.ok ? "Почта подтверждена. Вернитесь в приложение." : "Ссылка недействительна или истекла.";
  } catch {
    message.textContent = "Не удалось связаться с сервером. Попробуйте ещё раз.";
  } finally {
    button.disabled = false;
  }
});
