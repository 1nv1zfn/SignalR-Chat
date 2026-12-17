import { HubConnectionBuilder } from "@microsoft/signalr";

const chat = new HubConnectionBuilder().withUrl("/chat").withAutomaticReconnect().build();
const user = document.querySelector<HTMLInputElement>("#user")!;
const text = document.querySelector<HTMLInputElement>("#text")!;
const send = document.querySelector("button")!;

function add(message: string) {
  const item = document.createElement("li");
  item.textContent = message;
  document.querySelector("#messages")!.append(item);
}

chat.on("Receive", (name: string, message: string) => add(name + ": " + message));
chat.on("ReceiveSystem", (message: string) => add("Система: " + message));
chat.onreconnecting(() => send.disabled = true);
chat.onreconnected(() => send.disabled = false);
chat.onclose(() => add("Отключено"));

document.querySelector("form")!.onsubmit = async event => {
  event.preventDefault();
  await chat.invoke("Send", user.value, text.value);
  text.value = "";
};

chat.start().then(() => send.disabled = false).catch(() => add("Сервер недоступен"));
