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


        private readonly uint[] m_arrIndex = new uint[0x38]
        {
            0x01, 0xFB, 0x03, 0xEF, 0x07, 0xE5, 0x0D, 0xDF, 
            0x13, 0xC7, 0x1D, 0xC1, 0x25, 0xB5, 0x2B, 0xAD, 
            0x35, 0xA3, 0x3D, 0x97, 0x47, 0x8B, 0x4F, 0x83, 
            0x59, 0x71, 0x65, 0x6B, 0x67, 0x6D, 0x61, 0x7F, 
            0x53, 0x89, 0x49, 0x95, 0x43, 0x9D, 0x3B, 0xA7, 
            0x2F, 0xB3, 0x29, 0xBF, 0x1F, 0xC5, 0x17, 0xD3, 
            0x11, 0xE3, 0x0B, 0xE9, 0x05, 0xF1, 0x02, 0x00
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
            List<int> lstIndexEntropySet = new List<int>(arrEntropy.Length) { 0x00, 0x01, 0x02, 0x03 };

            //
            int iIndexEntropySet = RandomNumberGenerator.GetInt32(0x00, lstIndexEntropySet.Count);
            int iIndexEntropyValue = lstIndexEntropySet[iIndexEntropySet];
            {
                byte[] arrBase = RandomNumberGenerator.GetBytes(0x100);
                arrEntropy[iIndexEntropyValue] = arrBase[m_arrIndex[RandomNumberGenerator.GetInt32(0x00, m_arrIndex.Length)]];
                lstIndexEntropySet.Remove(iIndexEntropyValue);
            }

            //
            iIndexEntropySet = RandomNumberGenerator.GetInt32(0x00, lstIndexEntropySet.Count);
            iIndexEntropyValue = lstIndexEntropySet[iIndexEntropySet];
            {
                byte[] arrBase = RandomNumberGenerator.GetBytes(0x100);
                arrEntropy[iIndexEntropyValue] = arrBase[m_arrIndex[RandomNumberGenerator.GetInt32(0x00, m_arrIndex.Length)]];
                lstIndexEntropySet.Remove(iIndexEntropyValue);
            }

            //
            iIndexEntropySet = RandomNumberGenerator.GetInt32(0x00, lstIndexEntropySet.Count);
            iIndexEntropyValue = lstIndexEntropySet[iIndexEntropySet];
            {
                byte[] arrBase = RandomNumberGenerator.GetBytes(0x100);
                arrEntropy[iIndexEntropyValue] = arrBase[m_arrIndex[RandomNumberGenerator.GetInt32(0x00, m_arrIndex.Length)]];
                lstIndexEntropySet.Remove(iIndexEntropyValue);
            }

            //
            iIndexEntropySet = RandomNumberGenerator.GetInt32(0x00, lstIndexEntropySet.Count);
            iIndexEntropyValue = lstIndexEntropySet[iIndexEntropySet];
            {
                byte[] arrBase = RandomNumberGenerator.GetBytes(0x100);
                arrEntropy[iIndexEntropyValue] = arrBase[m_arrIndex[RandomNumberGenerator.GetInt32(0x00, m_arrIndex.Length)]];
                lstIndexEntropySet.Remove(iIndexEntropyValue);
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
