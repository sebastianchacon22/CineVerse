const API_URL = "http://localhost:5161/api";

async function obtenerGeneros() {
  const response = await fetch(`${API_URL}/generos`);
  return await response.json();
}

async function iniciarInicio() {
  await cargarGeneros("filtroGenero", true);
  await cargarPeliculas();
}

async function cargarGeneros(idSelect, incluirTodos = false) {
  const generos = await obtenerGeneros();
  const select = document.getElementById(idSelect);
  if (!select) return;

  select.innerHTML = incluirTodos ? '<option value="">Todos los géneros</option>' : "";

  generos.forEach(genero => {
    const option = document.createElement("option");
    option.value = genero.id;
    option.textContent = genero.nombre;
    select.appendChild(option);
  });
}

async function cargarPeliculas() {
  const titulo = document.getElementById("busquedaTitulo")?.value || "";
  const generoId = document.getElementById("filtroGenero")?.value || "";

  let url = `${API_URL}/peliculas`;
  const params = [];

  if (titulo) params.push(`titulo=${encodeURIComponent(titulo)}`);
  if (generoId) params.push(`generoId=${generoId}`);
  if (params.length > 0) url += `?${params.join("&")}`;

  const response = await fetch(url);
  const peliculas = await response.json();

  const container = document.getElementById("contenedorPeliculas") || document.getElementById("contenedorAdminPeliculas");
  if (!container) return;

  container.innerHTML = "";

  peliculas.forEach(pelicula => {
    const card = document.createElement("div");
    card.className = "card";
    card.innerHTML = `
      <img src="${pelicula.imagenUrl || 'https://picsum.photos/400/600?random=20'}" alt="${pelicula.titulo}">
      <div class="card-content">
        <h3>${pelicula.titulo}</h3>
        <p><strong>Género:</strong> ${pelicula.nombreGenero}</p>
        <p><strong>Año:</strong> ${pelicula.anioEstreno}</p>
        <p><strong>Calificación:</strong> ${pelicula.calificacion}</p>
        <a href="detalle.html?id=${pelicula.id}">Ver detalle</a>
        ${document.getElementById("contenedorAdminPeliculas") ? `
          <br><br>
          <button onclick="editarPelicula(${pelicula.id})">Editar</button>
          <button onclick="eliminarPelicula(${pelicula.id})">Eliminar</button>
        ` : ""}
      </div>
    `;
    container.appendChild(card);
  });
}

async function cargarDetallePelicula() {
  const params = new URLSearchParams(window.location.search);
  const id = params.get("id");

  const response = await fetch(`${API_URL}/peliculas/${id}`);
  const pelicula = await response.json();

  const contenedor = document.getElementById("detallePelicula");
  contenedor.innerHTML = `
    <div class="card">
      <img src="${pelicula.imagenUrl || 'https://picsum.photos/400/600?random=30'}" alt="${pelicula.titulo}">
      <div class="card-content">
        <h2>${pelicula.titulo}</h2>
        <p><strong>Descripción:</strong> ${pelicula.descripcion}</p>
        <p><strong>Director:</strong> ${pelicula.director}</p>
        <p><strong>Año de estreno:</strong> ${pelicula.anioEstreno}</p>
        <p><strong>Duración:</strong> ${pelicula.duracionMinutos} minutos</p>
        <p><strong>Calificación:</strong> ${pelicula.calificacion}</p>
        <p><strong>Género:</strong> ${pelicula.nombreGenero}</p>
      </div>
    </div>
  `;
}

function iniciarLogin() {
  const form = document.getElementById("formLogin");

  form.addEventListener("submit", async function (e) {
    e.preventDefault();

    const nombreUsuario = document.getElementById("nombreUsuario").value;
    const clave = document.getElementById("clave").value;

    const response = await fetch(`${API_URL}/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ nombreUsuario, clave })
    });

    const data = await response.json();

    if (response.ok) {
      localStorage.setItem("token", data.token);
      window.location.href = "admin.html";
    } else {
      document.getElementById("mensajeLogin").textContent = data.mensaje || "Error de autenticación";
    }
  });
}

async function iniciarAdmin() {
  const token = localStorage.getItem("token");

  if (!token) {
    window.location.href = "login.html";
    return;
  }

  await cargarGeneros("generoId", false);
  await cargarPeliculas();

  const form = document.getElementById("formPelicula");
  form.addEventListener("submit", guardarPelicula);
}

async function guardarPelicula(e) {
  e.preventDefault();

  const token = localStorage.getItem("token");
  const id = document.getElementById("peliculaId").value;

  const payload = {
    titulo: document.getElementById("titulo").value,
    descripcion: document.getElementById("descripcion").value,
    anioEstreno: parseInt(document.getElementById("anioEstreno").value),
    duracionMinutos: parseInt(document.getElementById("duracionMinutos").value),
    calificacion: parseFloat(document.getElementById("calificacion").value),
    director: document.getElementById("director").value,
    imagenUrl: document.getElementById("imagenUrl").value,
    generoId: parseInt(document.getElementById("generoId").value)
  };

  const method = id ? "PUT" : "POST";
  const url = id ? `${API_URL}/peliculas/${id}` : `${API_URL}/peliculas`;

  const response = await fetch(url, {
    method,
    headers: {
      "Content-Type": "application/json",
      "Authorization": `Bearer ${token}`
    },
    body: JSON.stringify(payload)
  });

  if (response.ok) {
    document.getElementById("mensajeAdmin").textContent = "Película guardada correctamente.";
    document.getElementById("formPelicula").reset();
    document.getElementById("peliculaId").value = "";
    await cargarPeliculas();
  } else {
    document.getElementById("mensajeAdmin").textContent = "No se pudo guardar la película.";
  }
}

async function editarPelicula(id) {
  const response = await fetch(`${API_URL}/peliculas/${id}`);
  const pelicula = await response.json();

  document.getElementById("peliculaId").value = pelicula.id;
  document.getElementById("titulo").value = pelicula.titulo;
  document.getElementById("descripcion").value = pelicula.descripcion;
  document.getElementById("anioEstreno").value = pelicula.anioEstreno;
  document.getElementById("duracionMinutos").value = pelicula.duracionMinutos;
  document.getElementById("calificacion").value = pelicula.calificacion;
  document.getElementById("director").value = pelicula.director;
  document.getElementById("imagenUrl").value = pelicula.imagenUrl || "";
  document.getElementById("generoId").value = pelicula.generoId;
}

async function eliminarPelicula(id) {
  const token = localStorage.getItem("token");
  const confirmado = confirm("¿Deseas eliminar esta película?");

  if (!confirmado) return;

  const response = await fetch(`${API_URL}/peliculas/${id}`, {
    method: "DELETE",
    headers: {
      "Authorization": `Bearer ${token}`
    }
  });

  if (response.ok) {
    await cargarPeliculas();
  } else {
    alert("No se pudo eliminar la película.");
  }
}
