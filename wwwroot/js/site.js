
document.addEventListener("click",function (e) {
    const btn=e.target.closest(".toggle-password");
    if (!btn)
     return;

    const input=document.getElementById(btn.getAttribute("data-target"));
    if (!input)
      return;

    const icon=btn.querySelector("i");
    if(input.type === "password") {
        input.type = "text";
        icon.classList.remove("bi-eye");
        icon.classList.add("bi-eye-slash");
    } else {
        input.type = "password";
        icon.classList.remove("bi-eye-slash");
        icon.classList.add("bi-eye");
    }
});