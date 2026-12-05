import { html, LitElement, nothing, type PropertyValues } from "lit";
import { customElement, property, state } from "lit/decorators.js";

/*
	<elevator-video>, a YouTube or Vimeo video (the _Video partial): the server renders its poster in a link to the video's
	page (.video__link), so nothing loads from YouTube or Vimeo until a visitor plays it. Clicking the link swaps it for
	the player (src, titled with label), which plays straight away. pause() pauses it, e.g. when the gallery moves to
	another slide. It renders in the light DOM, so video.css styles it.
*/
@customElement("elevator-video")
export class ElevatorVideo extends LitElement {
	/** The player's URL. */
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
		this.querySelector(".video__link")?.addEventListener("click", this.#play);
	}

	#play = (event: Event) => {
		event.preventDefault();
		this.querySelector(".video__link")?.remove();
		this.playing = true;
	};

	protected override updated(changed: PropertyValues<this>) {
		if (changed.has("playing") && this.playing) this.querySelector("iframe")?.focus();
	}

	/** Pauses the player, if it's playing, with YouTube's and Vimeo's messages: each ignores the other's. */
	pause() {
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
