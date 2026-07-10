using System;
using System.IO;

namespace ForspokenPhotoPatcher.Services
{
    public class PatcherService
    {
        private const string Pattern = "40 38 BB 20 02 00 00 74 ??";

        public string Patch(string exePath)
        {
            if (!File.Exists(exePath))
                return "[!] Executable not found.";

            string backupPath = exePath + ".bak";

            byte[] fileBytes = File.ReadAllBytes(exePath);
            int matchOffset = FindPattern(fileBytes, Pattern);

            if (matchOffset == -1)
                return "[!] Pattern not found. Already patched or wrong version.";

            int patchIndex = matchOffset + 7;

            if (patchIndex >= fileBytes.Length)
                return "[!] Patch offset out of bounds.";

            byte current = fileBytes[patchIndex];

            if (current == 0xEB)
                return "[*] Already patched.";

            if (current != 0x74)
                return "[!] Unexpected byte. Aborting.";

            if (!File.Exists(backupPath))
                File.Copy(exePath, backupPath);

            fileBytes[patchIndex] = 0xEB;
            File.WriteAllBytes(exePath, fileBytes);

            return "[+] Patch applied successfully.";
        }

        public string Restore(string exePath)
        {
            string backupPath = exePath + ".bak";

            if (!File.Exists(backupPath))
                return "[!] No backup found.";

            File.Copy(backupPath, exePath, true);
            return "[+] Restored original executable.";
        }

        private int FindPattern(byte[] data, string pattern)
        {
            var tokens = pattern.Split(' ');
            var sig = new int[tokens.Length];

            for (int i = 0; i < tokens.Length; i++)
                sig[i] = tokens[i] == "??" ? -1 : Convert.ToInt32(tokens[i], 16);

            for (int i = 0; i <= data.Length - sig.Length; i++)
            {
                bool match = true;

                for (int j = 0; j < sig.Length; j++)
                {
                    if (sig[j] != -1 && data[i + j] != sig[j])
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                    return i;
            }

            return -1;
        }
    }
}
