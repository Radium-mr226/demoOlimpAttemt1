using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoOlimpAttemt1.userClasses
{
    public static class ContractGenerator
    {
        public static void Create(String templatePath, string outputPath, Dictionary <string, string > vaues)
        {
            File.Copy(templatePath, outputPath, true);

            using (var fs = new FileStream(outputPath, FileMode.Open, FileAccess.ReadWrite)) 
            using (var zip = new ZipArchive(fs, ZipArchiveMode.Update))
            {
                var entry = zip.GetEntry("word/document.xml");
                string xml;
                using (var reader = new StreamReader(entry.Open(), Encoding.UTF8)) 
                    xml = reader.ReadToEnd();
                xml = Regex.Replace(xml, @"\{(?:<[^>]+>|[^{}<])*\}", m => Regex.Replace(m.Value, "<[^>]+>", ""));

                foreach ( var kv in vaues)
                    xml = xml.Replace("{" + kv.Key + "}", SecurityElement.Escape(kv.Value));

                xml = xml.Replace("<w:highlight w:val=\"yellow\"/>", "");

                entry.Delete();
                var newEntry = zip.CreateEntry("word/document.xml");
                using (var writer = new StreamWriter(newEntry.Open(), new UTF8Encoding(false)))
                    writer.Write(xml);
            }
        }
    }
}
