using System.Collections.ObjectModel;

namespace CarStatisticsApp.Models
{
    public class RequestVariable
    {
        
            public string Id { get; set; }

            public string Text { get; set; }

            public bool Elimination { get; set; }

            public bool Time { get; set; }

            public string Map { get; set; }
            
            public ObservableCollection<RequestVariableValue> Values { get; set; }

            public ObservableCollection<RequestVariableValue> SelectedValues { get; set; } = new ObservableCollection<RequestVariableValue>();

    }
}
