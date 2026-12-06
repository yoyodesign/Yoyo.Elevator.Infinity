import type { ElevatorSchemaTypeProperty, ManifestElevatorSchemaType } from "./schema-type.extension.js";

// Core's schema.org types. Every value must also be visible on the page, or search engines may ignore the markup.

const text = (alias: string, label: string, description?: string): ElevatorSchemaTypeProperty => ({
	alias,
	label,
	description,
	propertyEditorUiAlias: "Umb.PropertyEditorUi.TextBox",
});

const textArea = (alias: string, label: string, description?: string): ElevatorSchemaTypeProperty => ({
	alias,
	label,
	description,
	propertyEditorUiAlias: "Umb.PropertyEditorUi.TextArea",
});

const texts = (alias: string, label: string, description?: string): ElevatorSchemaTypeProperty => ({
	alias,
	label,
	description,
	propertyEditorUiAlias: "Umb.PropertyEditorUi.MultipleTextString",
});

/** A choice of values, e.g. the item's own subtype with the alias `@type`. */
const choice = (alias: string, label: string, items: Array<{ name: string; value: string }>, description?: string): ElevatorSchemaTypeProperty => ({
	alias,
	label,
	description,
	propertyEditorUiAlias: "Umb.PropertyEditorUi.RadioButtonList",
	config: [{ alias: "items", value: items }],
});

/** Items of other types inside this one, e.g. an organisation's address, edited like the property's own items. */
const nested = (alias: string, label: string, types: Array<string>, max?: number, description?: string): ElevatorSchemaTypeProperty => ({
	alias,
	label,
	description,
	propertyEditorUiAlias: "Yoyo.Elevator.PropertyEditorUi.Schema",
	config: [
		{ alias: "types", value: types },
		{ alias: "max", value: max },
	],
});

const type = (
	schemaType: string,
	label: string,
	icon: string,
	description: string,
	properties: Array<ElevatorSchemaTypeProperty>,
	nested = false,
): ManifestElevatorSchemaType => ({
	type: "elevatorSchemaType",
	alias: `Yoyo.Elevator.SchemaType.${schemaType}`,
	name: `Elevator ${label} Schema Type`,
	meta: { schemaType, label, description, icon, properties, nested },
});

export const manifests: Array<ManifestElevatorSchemaType> = [
	type("WebSite", "Website", "icon-globe", "The site's name, so search engines can show it in results. On the home page, anything left blank uses the site's name and URL.", [
		text("name", "Name"),
		text("alternateName", "Alternate name", "Another name for the site, e.g. an abbreviation."),
		text("url", "URL", "The site's home page."),
	]),
	type("WebPage", "Web page", "icon-document", "What kind of page this is, such as an about or contact page. Every page has its own web page schema, from its title, description and sharing image.", [
		choice("@type", "Page type", [
			{ name: "Web page", value: "WebPage" },
			{ name: "About page", value: "AboutPage" },
			{ name: "Contact page", value: "ContactPage" },
			{ name: "Collection page, listing other pages", value: "CollectionPage" },
			{ name: "Profile page, about a person", value: "ProfilePage" },
		]),
	]),
	type("Organization", "Organisation", "icon-company", "The company or organisation behind the site, on the home page and wherever it's added, such as the About page. Anything left blank uses the site's name, URL, logo and social links.", [
		text("name", "Name"),
		text("legalName", "Legal name", "The registered name, e.g. Yoyo Design Ltd."),
		textArea("description", "Description"),
		text("url", "URL", "The organisation's website."),
		text("logo", "Logo URL", "The full URL of the logo image."),
		text("email", "Email"),
		text("telephone", "Telephone"),
		nested("address", "Address", ["PostalAddress"], 1),
		nested("contactPoint", "Contact points", ["ContactPoint"], undefined, "Ways to reach a team, such as customer service or sales."),
		text("foundingDate", "Founding date", "The year, or the date as YYYY-MM-DD."),
		texts("sameAs", "Profiles", "The full URLs of the organisation's social profiles and other pages about it."),
	]),
	type("Article", "Article", "icon-newspaper", "An article, guide or story. On an article page, anything left blank uses the article's title, dates, image and authors.", [
		choice("@type", "Article type", [
			{ name: "Article", value: "Article" },
			{ name: "News article", value: "NewsArticle" },
			{ name: "Blog post", value: "BlogPosting" },
			{ name: "Technical article, such as a help guide", value: "TechArticle" },
		]),
		text("headline", "Headline"),
		textArea("description", "Description"),
		text("image", "Image URL", "The full URL of the article's main image."),
		nested("author", "Authors", ["Person"]),
	]),
	type("Service", "Service", "icon-handshake", "A service the organisation provides, such as training or design.", [
		text("name", "Name"),
		textArea("description", "Description"),
		text("serviceType", "Service type", "The kind of service, e.g. Symbol design."),
		text("areaServed", "Area served", "Where it's offered, e.g. United Kingdom."),
		nested("offers", "Offers", ["Offer"]),
	]),
	type("Product", "Product", "icon-box", "A product the organisation sells, with its prices.", [
		text("name", "Name"),
		textArea("description", "Description"),
		text("image", "Image URL", "The full URL of the product's image."),
		text("sku", "SKU", "The product's stock code."),
		nested("offers", "Offers", ["Offer"]),
	]),
	type("Person", "Person", "icon-user", "A person, such as an author or a member of the team.", [
		text("name", "Name"),
		text("jobTitle", "Job title"),
		text("url", "URL", "Their profile page."),
		text("image", "Image URL", "The full URL of their photo."),
		texts("sameAs", "Profiles", "The full URLs of their social profiles."),
	]),
	type(
		"Offer",
		"Offer",
		"icon-coins",
		"A price for a product or service.",
		[
			text("name", "Name", "e.g. Annual licence."),
			text("price", "Price", "The number only, e.g. 9.99."),
			text("priceCurrency", "Currency", "The three-letter code, e.g. GBP."),
			choice("availability", "Availability", [
				{ name: "In stock", value: "https://schema.org/InStock" },
				{ name: "Out of stock", value: "https://schema.org/OutOfStock" },
				{ name: "Pre-order", value: "https://schema.org/PreOrder" },
				{ name: "Online only", value: "https://schema.org/OnlineOnly" },
			]),
			text("url", "URL", "Where to buy it."),
		],
		true,
	),
	type(
		"PostalAddress",
		"Address",
		"icon-map-location",
		"A postal address.",
		[
			text("streetAddress", "Street address"),
			text("addressLocality", "Town or city"),
			text("addressRegion", "County or region"),
			text("postalCode", "Postcode"),
			text("addressCountry", "Country", "The two-letter code, e.g. GB."),
		],
		true,
	),
	type(
		"ContactPoint",
		"Contact point",
		"icon-phone",
		"A way to reach a team.",
		[
			text("contactType", "Contact type", "e.g. customer service, sales or technical support."),
			text("telephone", "Telephone"),
			text("email", "Email"),
			text("areaServed", "Area served", "e.g. GB, or leave blank for everywhere."),
			texts("availableLanguage", "Languages", "e.g. English."),
		],
		true,
	),
];
