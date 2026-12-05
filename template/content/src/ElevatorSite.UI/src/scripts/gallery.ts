import { html, LitElement, nothing } from "lit";
import { customElement, state } from "lit/decorators.js";

/*
	<elevator-gallery>, the Gallery component (galleryComponent.cshtml): the server renders its images and videos in a
	strip (.gallery__slides) that scrolls one at a time, so visitors can swipe it. This adds round previous and next
	buttons after it, going round at either end, either side of a dot for each slide that scrolls to it, the dot of the
	slide in view marked with aria-current, and pauses a video when the visitor moves to another slide. It renders in the
	light DOM, after the slides, so gallery.css styles it all.
*/
@customElement("elevator-gallery")
export class ElevatorGallery extends LitElement {
	/** The slide in view. */
	@state()
	index = 0;

	#slides?: HTMLElement | null;
	#count = 0;
	#onScroll = () => {
		const index = this.#current();
		if (index === this.index) return;
		this.index = index;
		this.#slides?.querySelectorAll("video").forEach((video) => video.pause());
		this.#slides?.querySelectorAll("elevator-video").forEach((video) => video.pause());
	};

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
				<button type="button" class="gallery__button" aria-label="Previous slide" @click=${() => this.#show(this.#current() - 1)}>
					<svg aria-hidden="true"><use href="/assets/icons.svg#chevron-left"></use></svg>
				</button>
				<div class="gallery__dots">
					${Array.from(
						{ length: this.#count },
						(_, i) => html`
							<button
								type="button"
								class="gallery__dot"
								aria-label="Slide ${i + 1}"
								aria-current=${i === this.index ? "true" : nothing}
								@click=${() => this.#show(i)}
							></button>
						`,
					)}
				</div>
				<button type="button" class="gallery__button" aria-label="Next slide" @click=${() => this.#show(this.#current() + 1)}>
					<svg aria-hidden="true"><use href="/assets/icons.svg#chevron-right"></use></svg>
				</button>
			</div>
		`;
	}
}

declare global {
	interface HTMLElementTagNameMap {
		"elevator-gallery": ElevatorGallery;
	}
}
