using System.Text.Json;
using System.Xml.Serialization;
using ism7mqtt;
using ism7mqtt.ISM7.Config;
using ism7mqtt.ISM7.Xml;

namespace ism7config;

internal class Program
{
    static async Task Main(string[] args)
    {
        var localizer = new Ism7Localizer("GBR");
        var parameterTemplates = LoadParameterTemplates();
        foreach (var parameter in parameterTemplates)
        {
            parameter.Name = localizer[parameter.Name];
        }
        var config = JsonSerializer.Deserialize<ConfigRoot>(File.ReadAllText("parameter.json"));
        using var stream = File.Create("parameter.commented.json");
        using var writer = new Utf8JsonWriter(stream, new JsonWriterOptions() { Indented = true });
        writer.WriteStartObject();
        writer.WriteNumber("TcpPort", config.TcpPort);
        writer.WritePropertyName("Devices");
        writer.WriteStartArray();
        foreach (var device in config.Devices)
        {
            writer.WriteStartObject();
            writer.WriteString("ReadBusAddress", device.ReadBusAddress);
            writer.WriteString("WriteBusAddress", device.WriteBusAddress);
            writer.WriteNumber("DeviceTemplateId", device.DeviceTemplateId);
            writer.WritePropertyName("Parameter");
            writer.WriteStartArray();
            foreach (var param in device.Parameter)
            {
                writer.WriteCommentValue(FindNameForParameter(param));
                writer.WriteNumberValue(param);
            }
            writer.WriteEndArray();
            writer.WriteEndObject();
        }
        writer.WriteEndArray();
        writer.WriteEndObject();

        string FindNameForParameter(int id)
        {
            var param = parameterTemplates.FirstOrDefault(p => p.PTID == id);
            return param.Name;
        }
    }

    private static List<ParameterDescriptor> LoadParameterTemplates()
    {
        var serializer = new XmlSerializer(typeof(ParameterTemplateConfig));
        using (var reader = new StringReader(Resources.ParameterTemplates))
        {
            var converter = (ParameterTemplateConfig)serializer.Deserialize(reader);
            return converter.ParameterList;
        }
    }
}
