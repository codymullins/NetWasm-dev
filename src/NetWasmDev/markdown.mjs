export function renderMarkdown(element, html) {
  element.innerHTML = html;

  for (const link of element.querySelectorAll("a")) {
    link.target = "_blank";
    link.rel = "noopener noreferrer";
  }
}
