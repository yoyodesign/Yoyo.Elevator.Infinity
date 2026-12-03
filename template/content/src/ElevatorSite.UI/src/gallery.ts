/*
	The Gallery component (galleryComponent.cshtml): its strip of images scrolls one at a time, and visitors can swipe
	it. This makes its previous and next buttons scroll it, going round at either end, makes each dot scroll to its
	image, and marks the dot of the image in view with aria-current.
*/
for (const gallery of document.querySelectorAll<HTMLElement>("[data-gallery]")) {
	const slides = gallery.querySelector<HTMLElement>(".gallery__slides");
	const dots = [...gallery.querySelectorAll<HTMLButtonElement>("[data-gallery-dot]")];
	if (!slides || dots.length === 0) continue;

	const current = () => Math.round(slides.scrollLeft / slides.clientWidth);
	const show = (index: number) => slides.scrollTo({ left: ((index + dots.length) % dots.length) * slides.clientWidth });

	gallery.querySelector("[data-gallery-previous]")?.addEventListener("click", () => show(current() - 1));
	gallery.querySelector("[data-gallery-next]")?.addEventListener("click", () => show(current() + 1));
	dots.forEach((dot, index) => dot.addEventListener("click", () => show(index)));

	slides.addEventListener("scroll", () => {
		const index = current();
		dots.forEach((dot, i) => (i === index ? dot.setAttribute("aria-current", "true") : dot.removeAttribute("aria-current")));
	});
}
