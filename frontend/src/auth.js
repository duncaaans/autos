export function saveAuth({ token, role, userId }) {
  localStorage.setItem("token", token);
  localStorage.setItem("role", role);
  localStorage.setItem("userId", String(userId));
}

export function clearAuth() {
  localStorage.removeItem("token");
  localStorage.removeItem("role");
  localStorage.removeItem("userId");
}

export function getRole() {
  return localStorage.getItem("role") || "";
}

export function isLoggedIn() {
  return !!localStorage.getItem("token");
}
