using Umbraco.Cms.Core.IO;
using Umbraco.Cms.Core.PropertyEditors;

namespace Yoyo.Elevator.PropertyEditors;

internal sealed class HeadingConfigurationEditor(IIOHelper ioHelper) : ConfigurationEditor<HeadingConfiguration>(ioHelper);
