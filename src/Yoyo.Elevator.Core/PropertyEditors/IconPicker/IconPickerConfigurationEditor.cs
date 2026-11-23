using Umbraco.Cms.Core.IO;
using Umbraco.Cms.Core.PropertyEditors;

namespace Yoyo.Elevator.PropertyEditors;

internal sealed class IconPickerConfigurationEditor(IIOHelper ioHelper) : ConfigurationEditor<IconPickerConfiguration>(ioHelper);
