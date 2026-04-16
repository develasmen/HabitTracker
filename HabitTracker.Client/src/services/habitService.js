const API_URL = "http://localhost:5180/api/habits";

export async function obtenerHabits() {
  const res = await fetch(API_URL);
  if (!res.ok) throw new Error("Error al obtener hábitos");
  return res.json();
}

export async function crearHabit(dto) {
  const res = await fetch(API_URL, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(dto),
  });
  if (!res.ok) throw new Error("Error al crear hábito");
  return res.json();
}

export async function eliminarHabit(id) {
  const res = await fetch(`${API_URL}/${id}`, { method: "DELETE" });
  if (!res.ok) throw new Error("Error al eliminar hábito");
}

export async function registrarLog(dto) {
  const res = await fetch(`${API_URL}/log`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(dto),
  });
  if (!res.ok) throw new Error("Error al registrar log");
}