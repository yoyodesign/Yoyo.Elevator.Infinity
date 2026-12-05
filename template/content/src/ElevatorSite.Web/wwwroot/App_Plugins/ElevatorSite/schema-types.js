// The schema.org types editors can add with the Elevator Schema property editor, on top of Elevator's own (Website and
// Organisation). Add a type with a new alias, or replace one of Elevator's with `overwrites`. A replacement should keep
// the same `schemaType`, so items already saved with the old one can still be edited.
// Each property's alias is the schema.org property it sets, so it must be the schema.org name. An item merges with a
// schema provider's item of its type, so fields an editor leaves blank keep the provider's values.
const textBox = "Umb.PropertyEditorUi.TextBox";

export const manifests = [
	// {
	// 	type: "elevatorSchemaType",
	// 	alias: "ElevatorSite.SchemaType.Organization",
	// 	name: "Organisation Schema Type",
	// 	overwrites: "Yoyo.Elevator.SchemaType.Organization",
	// 	meta: {
	// 		schemaType: "Organization",
	// 		label: "Organisation",
	// 		description:
	// 			"The company behind the site, with its legal details, logo and profiles.",
	// 		icon: "icon-company",
	// 		properties: [
	// 			{
	// 				alias: "name",
	// 				label: "Name",
	// 				propertyEditorUiAlias: textBox,
	// 			},
	// 			{
	// 				alias: "legalName",
	// 				label: "Legal name",
	// 				description:
	// 					"The registered company name, e.g. Yoyo Design Ltd.",
	// 				propertyEditorUiAlias: textBox,
	// 			},
	// 			{
	// 				alias: "description",
	// 				label: "Description",
	// 				propertyEditorUiAlias: "Umb.PropertyEditorUi.TextArea",
	// 			},
	// 			{
	// 				alias: "foundingDate",
	// 				label: "Founding date",
	// 				description: "The year, or the date as YYYY-MM-DD.",
	// 				propertyEditorUiAlias: textBox,
	// 			},
	// 			{
	// 				alias: "url",
	// 				label: "URL",
	// 				description: "The organisation's website.",
	// 				propertyEditorUiAlias: textBox,
	// 			},
	// 			{
	// 				alias: "logo",
	// 				label: "Logo URL",
	// 				description: "The full URL of the logo image.",
	// 				propertyEditorUiAlias: textBox,
	// 			},
	// 			{
	// 				alias: "email",
	// 				label: "Email",
	// 				propertyEditorUiAlias: textBox,
	// 			},
	// 			{
	// 				alias: "telephone",
	// 				label: "Telephone",
	// 				propertyEditorUiAlias: textBox,
	// 			},
	// 			{
	// 				alias: "sameAs",
	// 				label: "Profiles",
	// 				description:
	// 					"The full URLs of the organisation's social profiles and other pages about it.",
	// 				propertyEditorUiAlias:
	// 					"Umb.PropertyEditorUi.MultipleTextString",
	// 			},
	// 		],
	// 	},
	// },
];
