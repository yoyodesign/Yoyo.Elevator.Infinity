import { html, LitElement, nothing, type PropertyValues } from "lit";
import { customElement, property, state } from "lit/decorators.js";

/*
	<elevator-video>, a video (the _Video partial): the server renders its poster in a link to the video (.video__link),
	which plays it in place, so the link acts as a button, and Space plays it too. An uploaded video is the <video>
	under the poster: playing it shows its controls. An online one (src) swaps the poster for the player, titled with
	label, so nothing loads from YouTube or Vimeo until a visitor plays it. Either plays straight away. pause() pauses
	it, e.g. when the gallery moves to another slide. It renders in the light DOM, so video.css styles it.
*/
@customElement("elevator-video")
export class ElevatorVideo extends LitElement {
	/** An online video's player URL. */
	@property()
	src = "";

	/** The player's title, for screen readers. */
	@property()
	label = "";

	/** Whether the player has replaced the poster. */
	@state()
	playing = false;

	protected override createRenderRoot() {
		return this;
	}

	override connectedCallback() {
		super.connectedCallback();
		const link = this.querySelector(".video__link");
		link?.setAttribute("role", "button");
		link?.addEventListener("click", this.#play);
		link?.addEventListener("keydown", (event) => (event as KeyboardEvent).key === " " && this.#play(event));
		this.#sharpen();
	}

	#play = (event: Event) => {
		event.preventDefault();
		this.querySelector(".video__link")?.remove();

		const video = this.querySelector("video");
		if (!video) {
			this.playing = true;
			return;
		}

		video.controls = true;
		video.focus();
		// If the browser won't play it yet, its controls will.
		video.play().catch(() => {});
	};

	/**
	 * Once a thumbnail without a poster has loaded, swaps it for the provider's sharper one (data-large-src), if it has
	 * one: YouTube answers for one it hasn't with a 120px-wide placeholder.
	 */
	#sharpen() {
		const thumbnail = this.querySelector<HTMLImageElement>("img[data-large-src]");
		if (!thumbnail?.dataset.largeSrc) return;

		const swap = () => {
			const large = new Image();
			large.onload = () => {
				if (large.naturalWidth > 120) thumbnail.src = large.src;
			};
			large.src = thumbnail.dataset.largeSrc!;
		};
		if (thumbnail.complete) swap();
		else thumbnail.addEventListener("load", swap, { once: true });
	}

	protected override updated(changed: PropertyValues<this>) {
		if (changed.has("playing") && this.playing) this.querySelector("iframe")?.focus();
	}

	/** Pauses the video, if it's playing: an online one with YouTube's and Vimeo's messages, as each ignores the other's. */
	pause() {
		this.querySelector("video")?.pause();

		const player = this.querySelector("iframe");
		if (!player?.contentWindow) return;
		const origin = new URL(player.src).origin;
		player.contentWindow.postMessage(JSON.stringify({ event: "command", func: "pauseVideo", args: [] }), origin);
		player.contentWindow.postMessage(JSON.stringify({ method: "pause" }), origin);
	}

	override render() {
		if (!this.playing) return nothing;

		return html`
			<iframe src=${this.src} title=${this.label} allow="autoplay; encrypted-media; fullscreen; picture-in-picture" allowfullscreen></iframe>
		`;
	}
}

declare global {
	interface HTMLElementTagNameMap {
		"elevator-video": ElevatorVideo;
	}
}
