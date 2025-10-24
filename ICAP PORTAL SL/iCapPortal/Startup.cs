using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(iCapPortal.Startup))]
namespace iCapPortal
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
