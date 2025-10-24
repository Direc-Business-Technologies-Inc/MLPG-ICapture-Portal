using DirecLayer;
using iCapPortal.Models;
using InfrastructureLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace iCapPortal.Services
{
    public class DataHelperServices: IDataHelperRepository
    {
        public MsSqlAccess sql = new MsSqlAccess();
        public QueryHelper query = new QueryHelper();
        private readonly ApplicationDbContext db = new ApplicationDbContext();

    }
}