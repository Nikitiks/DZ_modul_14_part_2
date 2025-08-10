using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ_modul_14_part_2
{

    class Projector
    {
        public void TurnOn()
        {
            Console.WriteLine("Projector is ON");
        }
        public void TurnOff()
        {
            Console.WriteLine("Projector is OFF");
        }
    }

    class SoundSystem
    {
        public int Volume { get; set; }
        public void SetVolume(int volume)
        {
            Volume = volume;
            Console.WriteLine("Volume set to " + volume);
        }
        public void Mute()
        {
            Console.WriteLine("Sound is muted");
        }
    }

    class StreamingService
    {
        public string title { get; set; }
        public void PlayMovie(string title)
        {
            this.title = title;
            Console.WriteLine("Playing movie: " + this.title);
        }
        public void StopMovie()
        {
            Console.WriteLine("Stop movie: " + title);
        }
    }

    class Home­Theater­Facade
    {
        public Projector Projector { get; set; }
        public SoundSystem SoundSystem { get; set; }
        public StreamingService StreamingService { get; set; }

        public void StartMovie(string title)
        {
            Projector.TurnOn();
            SoundSystem.SetVolume(50);
            StreamingService.PlayMovie(title);
        }
        public void StopMovie()
        {
            StreamingService.StopMovie();
            Projector.TurnOff();
            SoundSystem.Mute();
        }
    }

    interface IDeliveryObserver
    {
        public void Update(string status);
    }
    class Customer : IDeliveryObserver
    {
        public string name { get; set; }
        public string numOrder { get; set; }
        private string statusOrder;
        public Customer(string name)
        {
            this.name = name;
        }

        public void Update(string status)
        {
            Console.WriteLine($"{name} notified: {numOrder} is now {status}" );
            statusOrder = status;
        }
    }
    class DeliveryOrder
    {
        private List<IDeliveryObserver> deliveries = new List<IDeliveryObserver>();

        private string status = "none";
        public string Status { get => status; set
            {
                if (value != null)
                {
                    status = value;
                    NotifyObservers();
                }
            } 
        } 

        public string Order { get; set; }
        public DeliveryOrder(string numOrder)
        {
            Order = numOrder;
        }
        public void SetStatus(string status)
        {
            if(status != null)
            {
                Status = status;
                NotifyObservers();
            }
        }
        public void AddObserver(IDeliveryObserver observer)
        {
            deliveries.Add(observer);
            if (observer is Customer realObj)
            {
                Console.WriteLine($"Add observer {realObj.name}");
                realObj.numOrder = Order;
            }
        }
        public void RemoveObserver(IDeliveryObserver observer)
        {
            if (deliveries.Remove(observer) && observer is Customer realObj)
            {
                Console.WriteLine("Remove observer " + realObj.name);
                realObj.numOrder = "none";
            }
            else
            {
                Console.WriteLine("Observer not from container ");
            }
        }
        private void NotifyObservers()
        {
            deliveries.ForEach(d => d.Update(Status));
        }
    }

    interface ITextFormatter
    {
        public string Format(string text);
    }

    class UpperCaseFormatter : ITextFormatter
    {
        public string Format(string text)
        {
            return text.ToUpper();
        }
    }
    class LowerCaseFormatter : ITextFormatter
    {
        public string Format(string text)
        {
            return text.ToLower();
        }
    }
    class TitleCaseFormatter : ITextFormatter
    {
        public string Format(string text)
        {
            string[] words = text.Split(' ');
            string[] red = words.Select(w => char.ToUpper(w[0]) + w.Substring(1).ToLower()).ToArray();
            return string.Join(" ",red);
            
        }
    }

    class TextEditor
    {
        private ITextFormatter Formatter { get; set; }

        public TextEditor(ITextFormatter formatter)
        {
            Formatter = formatter;
        }
        public void SetFormatter(ITextFormatter formatter)
        {
            Formatter = formatter;
        }

        public string FormatText(string txt)
        {
            return Formatter.Format(txt);
        }
    }

}
