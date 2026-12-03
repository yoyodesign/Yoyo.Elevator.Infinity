import { html, LitElement, nothing } from "lit";

/*
	<elevator-gallery>, the Gallery component (galleryComponent.cshtml): the server renders its images in a strip
	(.gallery__slides) that scrolls one at a time, so visitors can swipe it. This adds round previous and next buttons
	after it, going round at either end, either side of a dot for each image that scrolls to it, the dot of the image in
	view marked with aria-current. It renders in the light DOM, after the images, so gallery.css styles it all.
*/
class ElevatorGallery extends LitElement {
	static override properties = { index: { state: true } };

	/** The image in view. */
	declare index: number;

	#slides?: HTMLElement | null;
	#count = 0;
	#onScroll = () => (this.index = this.#current());

	constructor() {
		super();
		this.index = 0;
	}

	protected override createRenderRoot() {
		return this;
	}

	override connectedCallback() {
		super.connectedCallback();
		this.#slides = this.querySelector<HTMLElement>(".gallery__slides");
		this.#count = this.#slides?.children.length ?? 0;
		this.#slides?.addEventListener("scroll", this.#onScroll);
	}

	override disconnectedCallback() {
		super.disconnectedCallback();
		this.#slides?.removeEventListener("scroll", this.#onScroll);
	}

	#current() {
		return this.#slides ? Math.round(this.#slides.scrollLeft / this.#slides.clientWidth) : 0;
	}

	#show(index: number) {
		this.#slides?.scrollTo({ left: ((index + this.#count) % this.#count) * this.#slides.clientWidth });
	}

	override render() {
		if (this.#count < 2) return nothing;

		return html`
			<div class="gallery__controls">
				<button type="button" class="gallery__button" aria-label="Previous image" @click=${() => this.#show(this.#current() - 1)}>
					<svg aria-hidden="true"><use href="/assets/icons.svg#chevron-left"></use></svg>
				</button>
				<div class="gallery__dots">
					${Array.from(
						{ length: this.#count },
						(_, i) => html`
							<button
								type="button"
								class="gallery__dot"
								aria-label="Image ${i + 1}"
								aria-current=${i === this.index ? "true" : nothing}
								@click=${() => this.#show(i)}
							></button>
						`,
					)}
				</div>
				<button type="button" class="gallery__button" aria-label="Next image" @click=${() => this.#show(this.#current() + 1)}>
					<svg aria-hidden="true"><use href="/assets/icons.svg#chevron-right"></use></svg>
				</button>
			</div>
		`;
	}
}

customElements.define("elevator-gallery", ElevatorGallery);
