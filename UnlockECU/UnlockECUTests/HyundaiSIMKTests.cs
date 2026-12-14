using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnlockECU;

namespace UnlockECUTests
{
    public class HyundaiSIMKTests
    {
        private List<Definition> definitions;
        private SecurityProvider provider;

        [SetUp]
        public void Setup()
        {
            string dbPath = Path.Combine(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
                "Library",
                "db.json");
            string definitionJson = File.ReadAllText(dbPath);
            definitions = System.Text.Json.JsonSerializer.Deserialize<List<Definition>>(definitionJson);
            provider = SecurityProvider.GetSecurityProviders().Find(x => x.GetProviderName() == "HyundaiSIMKAlgo");
        }

        // Expected keys generated with GKFlasher's calculate_key (flasher/ecu.py)
        [TestCase("0001", "FFFF")]
        [TestCase("1234", "F1EC")]
        [TestCase("8000", "8000")]
        [TestCase("A55A", "6336")]
        [TestCase("BEEF", "95A5")]
        [TestCase("FFFF", "5555")]
        public void KnownKeyPairs(string seedHex, string expectedKeyHex)
        {
            Definition def = definitions.Find(d => d.EcuName == "SIMK4x" && d.AccessLevel == 1);
            Assert.IsNotNull(def, "Definition for SIMK4x level 1 should exist in db.json");

            byte[] seed = BitUtility.BytesFromHex(seedHex);
            byte[] expectedKey = BitUtility.BytesFromHex(expectedKeyHex);
            byte[] outKey = new byte[2];

            bool result = provider.GenerateKey(seed, outKey, 1, def.Parameters);

            Assert.IsTrue(result, "GenerateKey should return true");
            Assert.AreEqual(expectedKey, outKey,
                $"Key mismatch: seed={seedHex}, expected={expectedKeyHex}, got={BitUtility.BytesToHex(outKey).ToUpper()}");
        }
    }
}
