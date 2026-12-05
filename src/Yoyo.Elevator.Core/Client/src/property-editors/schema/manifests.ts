const textBox = "Umb.PropertyEditorUi.TextBox";

export const manifests: Array<UmbExtensionManifest> = [
	{
		type: "propertyEditorUi",
		alias: "Yoyo.Elevator.PropertyEditorUi.Schema",
		name: "Elevator Schema Property Editor UI",
		element: () => import("./schema.element.js"),
		meta: {
			label: "Schema",
			icon: "icon-code",
			group: "Elevator",
			propertyEditorSchemaAlias: "Yoyo.Elevator.Schema",
			supportsReadOnly: true,
		},
	},
	{
		type: "modal",
		alias: "Yoyo.Elevator.Modal.SchemaItem",
		name: "Elevator Schema Item Modal",
		element: () => import("./schema-item-modal.element.js"),
	},
	{
		type: "elevatorSchemaType",
		alias: "Yoyo.Elevator.SchemaType.WebSite",
		name: "Elevator Website Schema Type",
		meta: {
			schemaType: "WebSite",
			label: "Website",
			description: "The site's name, so search engines can show it in results. On the home page, anything left blank uses the site's name and URL.",
			icon: "icon-globe",
			properties: [
				{ alias: "name", label: "Name", propertyEditorUiAlias: textBox },
				{
					alias: "alternateName",
					label: "Alternate name",
					description: "Another name for the site, e.g. an abbreviation.",
					propertyEditorUiAlias: textBox,
				},
				{ alias: "url", label: "URL", description: "The site's home page.", propertyEditorUiAlias: textBox },
			],
		},
	},
	{
		type: "elevatorSchemaType",
		alias: "Yoyo.Elevator.SchemaType.WebPage",
		name: "Elevator Web Page Schema Type",
		meta: {
			schemaType: "WebPage",
			label: "Web page",
			description: "What kind of page this is, such as an about or contact page. Every page has its own web page schema, from its title, description and sharing image.",
			icon: "icon-document",
			properties: [
				{
					// An @type value is the item's type, in place of WebPage.
					alias: "@type",
					label: "Page type",
					propertyEditorUiAlias: "Umb.PropertyEditorUi.RadioButtonList",
					config: [
						{
							alias: "items",
							value: [
								{ name: "Web page", value: "WebPage" },
								{ name: "About page", value: "AboutPage" },
								{ name: "Contact page", value: "ContactPage" },
								{ name: "Collection page, listing other pages", value: "CollectionPage" },
								{ name: "Profile page, about a person", value: "ProfilePage" },
							],
						},
					],
				},
			],
		},
	},
	{
		type: "elevatorSchemaType",
		alias: "Yoyo.Elevator.SchemaType.Organization",
		name: "Elevator Organisation Schema Type",
		meta: {
			schemaType: "Organization",
			label: "Organisation",
			description: "The company or organisation behind the site, with its logo and profiles. On the home page, anything left blank uses the site's name, URL, logo and social links.",
			icon: "icon-company",
			properties: [
				{ alias: "name", label: "Name", propertyEditorUiAlias: textBox },
				{ alias: "url", label: "URL", description: "The organisation's website.", propertyEditorUiAlias: textBox },
				{ alias: "logo", label: "Logo URL", description: "The full URL of the logo image.", propertyEditorUiAlias: textBox },
				{ alias: "email", label: "Email", propertyEditorUiAlias: textBox },
				{ alias: "telephone", label: "Telephone", propertyEditorUiAlias: textBox },
				{
					alias: "sameAs",
					label: "Profiles",
					description: "The full URLs of the organisation's social profiles and other pages about it.",
					propertyEditorUiAlias: "Umb.PropertyEditorUi.MultipleTextString",
				},
			],
		},
	},
];
