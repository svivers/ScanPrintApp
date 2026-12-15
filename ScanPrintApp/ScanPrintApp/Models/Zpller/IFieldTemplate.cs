using System.Text;

namespace ScanPrintApp.Models.Zpller
{
    public interface IFieldTemplate
    {
        public void Append(StringBuilder builder);
    }
}
