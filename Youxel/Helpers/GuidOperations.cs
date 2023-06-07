using System;
using System.Collections.Generic;
using System.Text;

namespace Youxel.Helpers
{
   public class GuidOperations
    {
        public static Guid ToGuid(int value)
        {
            byte[] bytes = new byte[16];
            BitConverter.GetBytes(value).CopyTo(bytes, 0);
            return new Guid(bytes);
        }


        public static int ToInt(string StGuid)
        {
            Guid newGuid = Guid.Parse(StGuid);
            var bytes = newGuid.ToByteArray();
            return BitConverter.ToInt32(bytes, 0);
        }
    }
}
