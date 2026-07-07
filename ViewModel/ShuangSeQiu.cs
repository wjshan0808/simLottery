using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace simLottery.ViewModel
{
    internal class ShuangSeQiu : Lottery
    {
        public string RedNumber01
        {
            get => m_strRedNumber01;
            private set
            {
                if (m_strRedNumber01 != value)
                {
                    m_strRedNumber01 = value;

                    OnPropertyChanged();
                }
            }
        }
        public string RedNumber02
        {
            get => m_strRedNumber02;
            private set
            {
                if (m_strRedNumber02 != value)
                {
                    m_strRedNumber02 = value;

                    OnPropertyChanged();
                }
            }
        }
        public string RedNumber03
        {
            get => m_strRedNumber03;
            private set
            {
                if (m_strRedNumber03 != value)
                {
                    m_strRedNumber03 = value;

                    OnPropertyChanged();
                }
            }
        }
        public string RedNumber04
        {
            get => m_strRedNumber04;
            private set
            {
                if (m_strRedNumber04 != value)
                {
                    m_strRedNumber04 = value;

                    OnPropertyChanged();
                }
            }
        }
        public string RedNumber05
        {
            get => m_strRedNumber05;
            private set
            {
                if (m_strRedNumber05 != value)
                {
                    m_strRedNumber05 = value;

                    OnPropertyChanged();
                }
            }
        }
        public string RedNumber06
        {
            get => m_strRedNumber06;
            private set
            {
                if (m_strRedNumber06 != value)
                {
                    m_strRedNumber06 = value;

                    OnPropertyChanged();
                }
            }
        }

        //
        public string BlueNumber01 
        {
            get => m_strBlueNumber01; 
            private set
            {
                if(m_strBlueNumber01 != value)
                {
                    m_strBlueNumber01 = value;

                    OnPropertyChanged();
                }
            }
        }


        private const string NumberXX = "--";
        private string m_strRedNumber01 = NumberXX; //1-33
        private string m_strRedNumber02 = NumberXX;
        private string m_strRedNumber03 = NumberXX;
        private string m_strRedNumber04 = NumberXX;
        private string m_strRedNumber05 = NumberXX;
        private string m_strRedNumber06 = NumberXX;
        private string m_strBlueNumber01 = NumberXX; //1-16
        private readonly uint[] m_arrRed = new uint[0x21]
        {
            0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08,
            0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10,
            0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17, 0x18,
            0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F, 0x20, 0x21
        };
        private readonly uint[] m_arrBlue = new uint[0x10]
        {
            0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08,
            0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10,
        };


        public ShuangSeQiu()
        {
            RollCommand = new Command(Roll);

            //
            Reset();
        }

        //private string m_strDown1 = string.Empty;
        //private string m_strDown2 = string.Empty;
        //private string m_strDown3 = string.Empty;
        //private string m_strDown4 = string.Empty;
        //private string m_strDown5 = string.Empty;
        //private string m_strDown6 = string.Empty;
        //private string m_strDown7 = string.Empty;
        //public string Down1 { get => m_strDown1; set { m_strDown1 = value; OnPropertyChanged(); } }
        //public string Down2 { get => m_strDown2; set { m_strDown2 = value; OnPropertyChanged(); } }
        //public string Down3 { get => m_strDown3; set { m_strDown3 = value; OnPropertyChanged(); } }
        //public string Down4 { get => m_strDown4; set { m_strDown4 = value; OnPropertyChanged(); } }
        //public string Down5 { get => m_strDown5; set { m_strDown5 = value; OnPropertyChanged(); } }
        //public string Down6 { get => m_strDown6; set { m_strDown6 = value; OnPropertyChanged(); } }
        //public string Down7 { get => m_strDown7; set { m_strDown7 = value; OnPropertyChanged(); } }


        public void Roll(object o)
        {
            Reset();

            //red
            Span<uint> spanRed = new Span<uint>(m_arrRed);

            RedNumber01 = Round(ref spanRed).ToString("D2");

            //Down2 = string.Join(",", spanRed.ToArray().Order()) + Environment.NewLine;
            RedNumber02 = Round(ref spanRed).ToString("D2");

            //Down3 = string.Join(",", spanRed.ToArray().Order()) + Environment.NewLine;
            RedNumber03 = Round(ref spanRed).ToString("D2");

            //Down4 = string.Join(",", spanRed.ToArray().Order()) + Environment.NewLine;
            RedNumber04 = Round(ref spanRed).ToString("D2");

            //Down5 = string.Join(",", spanRed.ToArray().Order()) + Environment.NewLine ;
            RedNumber05 = Round(ref spanRed).ToString("D2");

            //Down6 = string.Join(",", spanRed.ToArray().Order())  + Environment.NewLine;
            RedNumber06 = Round(ref spanRed).ToString("D2");

            //Down7 = string.Join(",", spanRed.ToArray().Order()) + Environment.NewLine;


            //blue
            Span<uint> spanBlue = new Span<uint>(m_arrBlue);

            BlueNumber01 = Round(ref spanBlue).ToString("D2");
        }


        public override void Reset()
        {
            RedNumber01 = NumberXX; //1-33
            RedNumber02 = NumberXX;
            RedNumber03 = NumberXX;
            RedNumber04 = NumberXX;
            RedNumber05 = NumberXX;
            RedNumber06 = NumberXX;
            BlueNumber01 = NumberXX; //1-16
        }
    }
}
