const btnMenu = document.getElementById("btnMenu");
const sideMenu = document.getElementById("sideMenu");

if (btnMenu && sideMenu) {
    btnMenu.addEventListener("click", () => {
        sideMenu.classList.toggle("open");
    });

    // close when clicking outside
    document.addEventListener("click", (e) => {
        const clickedInside = sideMenu.contains(e.target) || btnMenu.contains(e.target);
        if (!clickedInside) sideMenu.classList.remove("open");
    });
}

const btnProfile = document.getElementById("btnProfile");
const profileDropdown = document.getElementById("profileDropdown");

if (btnProfile && profileDropdown) {
    btnProfile.addEventListener("click", (e) => {
        e.stopPropagation();
        profileDropdown.style.display = profileDropdown.style.display === "block" ? "none" : "block";
    });

    document.addEventListener("click", () => {
        profileDropdown.style.display = "none";
    });
}

// cart qty helpers
window.incQty = function (id) {
    const el = document.getElementById("qty_" + id);
    if (!el) return;
    let v = parseInt(el.value || "1");
    v = Math.min(50, v + 1);
    el.value = v;
}
window.decQty = function (id) {
    const el = document.getElementById("qty_" + id);
    if (!el) return;
    let v = parseInt(el.value || "1");
    v = Math.max(1, v - 1);
    el.value = v;
}
