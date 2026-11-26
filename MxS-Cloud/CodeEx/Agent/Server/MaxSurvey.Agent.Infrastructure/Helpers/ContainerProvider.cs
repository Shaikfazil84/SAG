using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Registration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Infrastructure.Helpers
{
    public class ContainerProvider
    {
        private static CompositionContainer _container;

        public static CompositionContainer Container
        {
            get
            {
                if (_container == null)
                    ComposeParts();
                return _container;
            }
        }

        public static void ComposeParts()
        {
            AggregateCatalog catalog = new AggregateCatalog();
            string directoryPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

            if (Directory.Exists(directoryPath))
            {
                catalog.Catalogs.Add(new DirectoryCatalog(directoryPath, "*.dll"));
                catalog.Catalogs.Add(new DirectoryCatalog(directoryPath, "*.exe"));
            }

            if (Directory.Exists(directoryPath + @"\Plugins"))
            {
                catalog.Catalogs.Add(new DirectoryCatalog(directoryPath + @"\Plugins", "*.dll"));
            }

            var registration = new RegistrationBuilder();
            registration.ForType<RestClient>().SelectConstructor(builder => new RestClient()).Export<IRestClient>();
            catalog.Catalogs.Add(new AssemblyCatalog(typeof(RestClient).Assembly, registration));

            _container = new CompositionContainer(catalog);
            _container.ComposeParts();
        }
    }
}
