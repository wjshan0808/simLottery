using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace simLottery.ViewModel
{
    internal class DaLeTou : Lottery
    {
        public string BlueNumber01
        {
            get => m_strBlueNumber01;
            private set
            {
                if (m_strBlueNumber01 != value)
                {
                    m_strBlueNumber01 = value;

                    OnPropertyChanged();
                }
            }
        }
        public string BlueNumber02
        {
            get => m_strBlueNumber02;
            private set
            {
                if (m_strBlueNumber02 != value)
                {
                    m_strBlueNumber02 = value;

                    OnPropertyChanged();
                }
            }
        }
        public string BlueNumber03
        {
            get => m_strBlueNumber03;
            private set
            {
                if (m_strBlueNumber03 != value)
                {
                    m_strBlueNumber03 = value;

                    OnPropertyChanged();
                }
            }
        }
        public string BlueNumber04
        {
            get => m_strBlueNumber04;
            private set
            {
                if (m_strBlueNumber04 != value)
                {
                    m_strBlueNumber04 = value;

                    OnPropertyChanged();
                }
            }
        }
        public string BlueNumber05
        {
            get => m_strBlueNumber05;
            private set
            {
                if (m_strBlueNumber05 != value)
                {
                    m_strBlueNumber05 = value;

                    OnPropertyChanged();
                }
            }
        }

        //yellow
        public string YellowNumber01
        {
            get => m_strYellowNumber01;
            private set
            {
                if (m_strYellowNumber01 != value)
                {
                    m_strYellowNumber01 = value;

                    OnPropertyChanged();
                }
            }
        }
        public string YellowNumber02
        {
            get => m_strYellowNumber02;
            private set
            {
                if (m_strYellowNumber02 != value)
                {
                    m_strYellowNumber02 = value;

                    OnPropertyChanged();
                }
            }
        }

        //
        private const string NumberXX = "--";
        private string m_strBlueNumber01 = NumberXX; //1-35
        private string m_strBlueNumber02 = NumberXX;
        private string m_strBlueNumber03 = NumberXX;
        private string m_strBlueNumber04 = NumberXX;
        private string m_strBlueNumber05 = NumberXX;
        private string m_strYellowNumber01 = NumberXX; //1-12
        private string m_strYellowNumber02 = NumberXX;
        private readonly uint[] m_arrBlue = new uint[0x23]
        {
            0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08,
            0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10,
            0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17, 0x18,
            0x19, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x1F, 0x20,
            0x21, 0x22, 0x23
        };
        private readonly uint[] m_arrYellow = new uint[0x0C]
        {
            0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08,
            0x09, 0x0A, 0x0B, 0x0C,
        };


        public DaLeTou()
        {
            RollCommand = new Command(Roll);

            //
            Reset();
        }

        public void Roll(object o)
        {
            Reset();

            //blue
            Span<uint> spanBlue = new Span<uint>(m_arrBlue);

            BlueNumber01 = Round(ref spanBlue).ToString("D2");
            BlueNumber02 = Round(ref spanBlue).ToString("D2");
            BlueNumber03 = Round(ref spanBlue).ToString("D2");
            BlueNumber04 = Round(ref spanBlue).ToString("D2");
            BlueNumber05 = Round(ref spanBlue).ToString("D2");


            //yellow
            Span<uint> spanYellow = new Span<uint>(m_arrYellow);

            YellowNumber01 = Round(ref spanYellow).ToString("D2");
            YellowNumber02 = Round(ref spanYellow).ToString("D2");
        }

        public override void Reset()
        {
            BlueNumber01 = NumberXX; //1-33
            BlueNumber02 = NumberXX;
            BlueNumber03 = NumberXX;
            BlueNumber04 = NumberXX;
            BlueNumber05 = NumberXX;
            YellowNumber01 = NumberXX; //1-16
            YellowNumber02 = NumberXX;
        }
    }
}
