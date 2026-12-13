import "./style.css";

const menuButton = document.querySelector(".menu-toggle");
const nav = document.querySelector("#main-navigation");

menuButton?.addEventListener("click", () => {
  const isOpen = menuButton.getAttribute("aria-expanded") === "true";
  menuButton.setAttribute("aria-expanded", String(!isOpen));
  menuButton.setAttribute("aria-label", isOpen ? "Open navigation" : "Close navigation");
  nav?.classList.toggle("open", !isOpen);
});

nav?.querySelectorAll("a").forEach((link) => {
  link.addEventListener("click", () => {
    nav.classList.remove("open");
    menuButton?.setAttribute("aria-expanded", "false");
    menuButton?.setAttribute("aria-label", "Open navigation");
  });
});

const toast = document.querySelector(".toast");
let toastTimer;
document.querySelector(".social-copy")?.addEventListener("click", async (event) => {
  const button = event.currentTarget;
  const handle = button.dataset.copy;
  try {
    await navigator.clipboard.writeText(handle);
    if (toast) toast.textContent = `Discord username copied: ${handle}`;
  } catch {
    if (toast) toast.textContent = `Discord: ${handle}`;
  }
  toast?.classList.add("show");
  clearTimeout(toastTimer);
  toastTimer = setTimeout(() => toast?.classList.remove("show"), 2300);
});

const year = document.querySelector("#year");
if (year) year.textContent = String(new Date().getFullYear());

const revealItems = document.querySelectorAll(".reveal");
if ("IntersectionObserver" in window && !window.matchMedia("(prefers-reduced-motion: reduce)").matches) {
  document.documentElement.classList.add("motion-ready");
  const observer = new IntersectionObserver((entries, currentObserver) => {
    entries.forEach((entry) => {
      if (entry.isIntersecting) {
        entry.target.classList.add("is-visible");
        currentObserver.unobserve(entry.target);
      }
    });
  }, { threshold: 0.12, rootMargin: "0px 0px -36px 0px" });
  revealItems.forEach((item) => observer.observe(item));
}
