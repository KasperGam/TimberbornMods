
using AlternativeFuels.UI;
using Bindito.Core;
using Timberborn.EntityPanelSystem;
using Timberborn.TemplateInstantiation;
using Timberborn.Workshops;

namespace AlternativeFuels
{
    [Context("Game")]
    public class AlternativeFuelsConfigurator : Configurator
    {

        public class EntityPanelModuleProvider : IProvider<EntityPanelModule>
        {

            ManufactoryFuelsFragment _fuelsFragement;

            public EntityPanelModuleProvider(ManufactoryFuelsFragment fuelsFragment)
            {
                _fuelsFragement = fuelsFragment;
            }

            public EntityPanelModule Get()
            {
                EntityPanelModule.Builder builder = new EntityPanelModule.Builder();
                builder.AddMiddleFragment(_fuelsFragement);
                return builder.Build();
            }
        }

        protected override void Configure()
        {
            Bind<FuelGroupSpecService>().AsSingleton();
            Bind<AlternativeFuelRecipeService>().AsSingleton();
            Bind<ManufactoryFuelsFragment>().AsSingleton();
            Bind<ManufactoryAlternativeFuelSelection>().AsTransient();
            Bind<ManufactoryFuelsDropdownProvider>().AsTransient();
            MultiBind<EntityPanelModule>().ToProvider<EntityPanelModuleProvider>().AsSingleton();
            MultiBind<TemplateModule>().ToProvider(ProvideTemplateModule).AsSingleton();
        }

        private static TemplateModule ProvideTemplateModule()
        {
            var builder = new TemplateModule.Builder();
            builder.AddDecorator<Manufactory, ManufactoryAlternativeFuelSelection>();
            builder.AddDecorator<Manufactory, ManufactoryFuelsDropdownProvider>();

            return builder.Build();
        }
    }
}
