using System;
using System.Collections.Generic;
using System.Linq;

namespace CommonUtility
{
    public class GetToken
    {
        public string Token() => Convert.ToBase64String(((IEnumerable<byte>)BitConverter.GetBytes(DateTime.UtcNow.ToBinary())).Concat<byte>((IEnumerable<byte>)Guid.NewGuid().ToByteArray()).ToArray<byte>());
    }
}
