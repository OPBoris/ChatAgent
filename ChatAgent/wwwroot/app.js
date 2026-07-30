const messagesEl = document.getElementById("messages");
const formEl = document.getElementById("chat-form");
const inputEl = document.getElementById("message-input");
const sendButtonEl = document.getElementById("send-button");

const SESSION_STORAGE_KEY = "chatSessionId";

function getSessionId() {
  return sessionStorage.getItem(SESSION_STORAGE_KEY);
}

function setSessionId(sessionId) {
  sessionStorage.setItem(SESSION_STORAGE_KEY, sessionId);
}

function scrollToBottom() {
  messagesEl.scrollTop = messagesEl.scrollHeight;
}

function appendMessage({ sender, text, barcodeImage, issues }) {
  const wrapper = document.createElement("div");
  wrapper.className = `message ${sender}`;

  const senderLabel = document.createElement("div");
  senderLabel.className = "sender";
  senderLabel.textContent = sender === "kunde" ? "Kunde" : sender === "agent" ? "Agent" : "System";
  wrapper.appendChild(senderLabel);

  if (text) {
    const bubble = document.createElement("div");
    bubble.className = "bubble";
    bubble.textContent = text;
    wrapper.appendChild(bubble);
  }

  if (barcodeImage && barcodeImage.base64Data) {
    const img = document.createElement("img");
    img.className = "barcode-image";
    img.alt = "Erzeugter Barcode";
    img.src = `data:${barcodeImage.contentType};base64,${barcodeImage.base64Data}`;
    wrapper.appendChild(img);
  }

  if (issues && issues.length > 0) {
    const badgeList = document.createElement("div");
    badgeList.className = "badge-list";
    for (const issue of issues) {
      const badge = document.createElement("span");
      badge.className = "badge";
      badge.textContent = issue;
      badgeList.appendChild(badge);
    }
    wrapper.appendChild(badgeList);
  }

  messagesEl.appendChild(wrapper);
  scrollToBottom();
}

async function sendMessage(message) {
  const response = await fetch("/api/chat", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      sessionId: getSessionId(),
      message
    })
  });

  if (!response.ok) {
    throw new Error(`Server-Fehler: ${response.status}`);
  }

  return response.json();
}

formEl.addEventListener("submit", async (event) => {
  event.preventDefault();

  const message = inputEl.value.trim();
  if (!message) {
    return;
  }

  appendMessage({ sender: "kunde", text: message });
  inputEl.value = "";
  inputEl.disabled = true;
  sendButtonEl.disabled = true;

  try {
    const result = await sendMessage(message);
    setSessionId(result.sessionId);

    appendMessage({
      sender: "agent",
      text: result.assistantMessage,
      barcodeImage: result.barcodeImage,
      issues: result.issues
    });

    if (result.isComplete && result.barcodeImage) {
      appendMessage({
        sender: "system",
        text: "Alle Daten wurden erfolgreich gesammelt. Der Barcode wurde erstellt."
      });
    }
  } catch (error) {
    appendMessage({
      sender: "system",
      text: `Es ist ein Fehler aufgetreten: ${error.message}`
    });
  } finally {
    inputEl.disabled = false;
    sendButtonEl.disabled = false;
    inputEl.focus();
  }
});

appendMessage({
  sender: "agent",
  text: "Hallo! Ich helfe dir dabei, alle Daten für deine Getränkeetikette zu sammeln. Wie heißt dein Produkt?"
});
