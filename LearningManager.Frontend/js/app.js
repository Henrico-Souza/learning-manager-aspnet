const API_URL = "http://localhost:5068/api/learningitems";

const list = document.getElementById("learningList");
const form = document.getElementById("learningForm");

async function loadItems() {
  const response = await fetch(API_URL);
  const items = await response.json();

  console.log(items);

  list.innerHTML = "";

  items.forEach((item) => {
    const li = document.createElement("li");
    li.className =
      "list-group-item d-flex justify-content-between align-items-center";

    li.innerHTML = `
        <div class="d-flex align-items-center gap-2">
            <input 
                class="form-check-input mt-0 me-2"
                type="checkbox"
                ${item.isCompleted ? "checked" : ""}
            />

            <div class="${
              item.isCompleted ? "text-decoration-line-through text-muted" : ""
            }">
                <strong>${item.title}</strong><br/>
                <small>${item.description ?? ""}</small>
            </div>
        </div>  

        <button class="btn btn-danger btn-sm">Excluir</button>
    `;

    const checkbox = li.querySelector("input");

    checkbox.onchange = async () => {
      await fetch(`${API_URL}/${item.id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          ...item,
          isCompleted: checkbox.checked,
        }),
      });

      loadItems();
    };

    li.querySelector("button").onclick = async () => {
      await fetch(`${API_URL}/${item.id}`, { method: "DELETE" });
      loadItems();
    };

    list.appendChild(li);
  });
}

form.addEventListener("submit", async (e) => {
  e.preventDefault();

  const title = document.getElementById("title").value;
  const description = document.getElementById("description").value;

  await fetch(API_URL, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ title, description }),
  });

  form.reset();
  loadItems();
});

loadItems();
