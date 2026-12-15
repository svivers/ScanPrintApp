using System.Collections.Generic;
using System.Text;

namespace ScanPrintApp.Models.Zpller;

public class ZplPage
{
    private readonly IReadOnlyList<IFieldTemplate> m_templates;

    public static Builder Create() => new Builder();

    private ZplPage(IReadOnlyList<IFieldTemplate> templates)
    {
        m_templates = templates;
    }

    public string GetZpl()
    {
        StringBuilder builder = new StringBuilder();
        builder.Append(Zpl.ZPL_START);

        for (int i = 0; i < m_templates.Count; i++)
            m_templates[i].Append(builder);
        
        builder.Append(Zpl.ZPL_END);
        return builder.ToString();
    }

    public class Builder
    {
        private readonly List<IFieldTemplate> m_templates;

        public Builder() => m_templates = new List<IFieldTemplate>();

        public Builder Add(IFieldTemplate template)
        {
            m_templates.Add(template);
            return this;
        }

        public ZplPage Build()
        {
            return new ZplPage(m_templates);
        }
    }
}
