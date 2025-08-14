using System.IO.Compression;
using System.Reflection.Metadata;
using System.Text;

namespace WordUnlockerImpl
{
    public class WordUnlockerService
    {
        public void Unlock(string fileName)
        {
            using (var zipArchive = ZipFile.Open(fileName, ZipArchiveMode.Update))
            {
                var entryName = "word/settings.xml";

                var entry = zipArchive.GetEntry("word/settings.xml");
                StringBuilder settingText;
                using (StreamReader reader = new StreamReader(entry.Open()))
                {
                    settingText = new StringBuilder(reader.ReadToEnd());
                }
                var updatedSettingText = ReplaceEnforcementFlag(settingText);

                entry.Delete();
                var newEntry = zipArchive.CreateEntry(entryName);
                using (StreamWriter writer = new StreamWriter(newEntry.Open()))
                {
                    writer.Write(updatedSettingText);
                }
            }
        }

        private StringBuilder ReplaceEnforcementFlag(StringBuilder settingTxt)
        {
            var enforcementStrings = new []
            {
                "w:enforcement=\"true\"",
                "w:enforcement=\"1\"",
            };
            
            foreach (var enforcementString in enforcementStrings)
            {
                settingTxt = settingTxt.Replace(enforcementString, "w:enforcement=\"0\"");
            }
            return settingTxt;
        }
    }
}
