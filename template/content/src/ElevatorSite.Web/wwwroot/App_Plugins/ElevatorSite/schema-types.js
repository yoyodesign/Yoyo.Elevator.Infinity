// The schema.org types editors can add with the Elevator Schema property editor, on top of Core's own (Website, Web page,
// Organisation, Article, Service, Product and Person, and Offer, Address and Contact point inside them). Add a type with
// a new alias, or replace one of Core's with `overwrites`. A replacement should keep the same `schemaType`, so items
// already saved with the old one can still be edited.
// Each property's alias is the schema.org property it sets, so it must be the schema.org name. An item merges with a
// schema provider's item of its kind, so fields an editor leaves blank keep the provider's values. A field whose alias is
// `@type` picks the item's own type, such as a TechArticle for an Article. A field of items of other types, such as
// offers, uses the Elevator Schema editor with the types it allows (`types`) and how many (`max`). A type with
// `nested: true` is only offered in such fields. Every value must also be visible on the page.
const textBox = "Umb.PropertyEditorUi.TextBox";

export const manifests = [
	// {
	// 	type: "elevatorSchemaType",
	// 	alias: "ElevatorSite.SchemaType.SoftwareApplication",
	// 	name: "Software Application Schema Type",
	// 	meta: {
	// 		schemaType: "SoftwareApplication",
	// 		label: "Software application",
	// 		description: "An app or software product, with its prices.",
	// 		icon: "icon-application-window-alt",
	// 		properties: [
	// 			{ alias: "name", label: "Name", propertyEditorUiAlias: textBox },
	// 			{ alias: "description", label: "Description", propertyEditorUiAlias: "Umb.PropertyEditorUi.TextArea" },
	// 			{
	// 				alias: "applicationCategory",
	// 				label: "Category",
	// 				description: "e.g. EducationalApplication.",
	// 				propertyEditorUiAlias: textBox,
	// 			},
	// 			{
	// 				alias: "operatingSystem",
	// 				label: "Operating systems",
	// 				description: "e.g. Windows, macOS, Web browser.",
	// 				propertyEditorUiAlias: textBox,
	// 			},
	// 			{
	// 				alias: "offers",
	// 				label: "Offers",
	// 				propertyEditorUiAlias: "Yoyo.Elevator.PropertyEditorUi.Schema",
	// 				config: [{ alias: "types", value: ["Offer"] }],
	// 			},
	// 		],
	// 	},
	// },
];
