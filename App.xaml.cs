using dcasagalloS5.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace dcasagalloS5
{
    public partial class App : Application
    {
        public static PersonRepository _personRepo {  get; set; }

        public App(PersonRepository person)
        {
            InitializeComponent();
            _personRepo = person;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Views.vPersona());
        }
    }
}