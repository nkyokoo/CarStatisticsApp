using CarStatisticsApp.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarStatisticsApp.Models
{
    class CarType : INotifyPropertyChanged
    {
        private string name = "";
        public string Name
        {
            get { return name; }
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }
        private string id = "";
        public string Id {
            get { return id; } 
            set { 
                if (id != value) 
                { id = value; 
                  OnPropertyChanged(nameof(Id));
                } 
            } 
        }

        public ObservableCollection<RequestVariable> Variables { get; set; } = [];

        
      
        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
