using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Windows.Input;

namespace simLottery.ViewModel
{
    internal abstract class Lottery : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public required ICommand RollCommand { get; set; }


        private readonly uint[] m_arrIndex = new uint[0x07]
        {
            0x01, 0x05, 0x0B, 0x0D, 0x07, 0x03, 0x00
        };


        public abstract void Reset();

        public virtual uint Round(ref Span<uint> spanNumber)
        {
            //Fisher-Yates
            int iLength = spanNumber.Length;
            for (int iIndex = iLength - 0x01; iIndex >= 0x00; --iIndex)
            {
                int iIndexRandom = RandomNumberGenerator.GetInt32(iLength);

                (spanNumber[iIndex], spanNumber[iIndexRandom]) = (spanNumber[iIndexRandom], spanNumber[iIndex]);
            }

            //
            byte[] arrEntropy = new byte[0x04];
            byte[] arrBase = RandomNumberGenerator.GetBytes(0x10);
            for (int iIndex = 0x00; iIndex < arrEntropy.Length; ++iIndex)
            {
                arrEntropy[iIndex] = arrBase[m_arrIndex[RandomNumberGenerator.GetInt32(0x00, m_arrIndex.Length)]];
            }

            int iIndexNumber = (int)(BitConverter.ToUInt32(arrEntropy, 0x00) % iLength);
            uint uiNumber = spanNumber[iIndexNumber];

            //
            if (0x00 != iIndexNumber)
            {
                (spanNumber[0x00], spanNumber[iIndexNumber]) = (spanNumber[iIndexNumber], spanNumber[0x00]);
            }
            spanNumber = spanNumber.Slice(0x01);

            return uiNumber;
        }

        protected void OnPropertyChanged([CallerMemberName] string strName = "") 
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(strName));
        }
    }
}
