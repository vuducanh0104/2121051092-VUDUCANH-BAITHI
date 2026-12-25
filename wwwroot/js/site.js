const menuButton = document.getElementById("menuButton");
const headerNav = document.getElementById("headerNav");

function toggleMenu(open) {
  headerNav?.classList.toggle("open", open);
  menuButton?.setAttribute("aria-expanded", String(open));
}

menuButton?.addEventListener("click", () => {
  toggleMenu(!headerNav?.classList.contains("open"));
});

headerNav?.addEventListener("click", (event) => {
  if (event.target.closest("a")) {
    toggleMenu(false);
  }
});
