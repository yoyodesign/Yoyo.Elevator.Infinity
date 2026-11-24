import { UmbUfmComponentBase } from "@umbraco-cms/backoffice/ufm";
import "./component-label.element.js";

/** `{elevatorComponent:}`, for the label of a block: the component's name and a preview of its content. */
export class ElevatorComponentUfmApi extends UmbUfmComponentBase {
	render() {
		return "<ufm-elevator-component></ufm-elevator-component>";
	}
}

export { ElevatorComponentUfmApi as api };
