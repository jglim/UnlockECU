using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnlockECU
{
    /// <summary>
    /// HyundaiSIMKAlgo
    /// KWP2000 SecurityAccess level 1 (27 01 / 27 02) for Siemens SIMK41, SIMK43 and SIM2K engine ECUs (Hyundai/Kia)
    /// Reference implementation: GKFlasher https://github.com/dante383/gkflasher (flasher/ecu.py, calculate_key)
    /// The key register starts at K and is shifted left then XORed with the seed for 0x24 rounds, keeping 16 bits.
    /// After 16 rounds every bit of K has been shifted out, so the key depends only on the seed.
    /// K is kept as a parameter to stay faithful to the original routine.
    /// </summary>
    class HyundaiSIMKAlgo : SecurityProvider
    {
        public override bool GenerateKey(byte[] inSeed, byte[] outKey, int accessLevel, List<Parameter> parameters)
        {
            if ((inSeed.Length != 2) || (outKey.Length != 2))
            {
                return false;
            }
            byte[] k = GetParameterBytearray(parameters, "K");
            if (k.Length != 2)
            {
                return false;
            }

            ushort seed = (ushort)(inSeed[0] << 8 | inSeed[1]);
            ushort key = (ushort)(k[0] << 8 | k[1]);

            for (int i = 0; i < 0x24; i++)
            {
                key = (ushort)((key << 1) ^ seed);
            }

            outKey[0] = (byte)(key >> 8);
            outKey[1] = (byte)key;
            return true;
        }

        public override string GetProviderName()
        {
            return "HyundaiSIMKAlgo";
        }
    }
}
