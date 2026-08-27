// Decompiled with JetBrains decompiler
// Type: PangeaWMS.Models.WMSEntitiesDataContext
// Assembly: PangeaWMS, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 664A6011-B436-4D62-8334-5543DED863EA
// Assembly location: C:\Users\Juan.Leandro\OneDrive - Manufacturas Reymon S.A\Escritorio\PangeaWMS.dll

using System.Configuration;
using System.Data;
using System.Data.Linq;
using System.Data.Linq.Mapping;

namespace BI_REYMON.Models
{
    [Database(Name = "WMS_Pruebas")]
    public class WMSEntitiesDataContext : DataContext
    {
        private static MappingSource mappingSource = (MappingSource)new AttributeMappingSource();

        public WMSEntitiesDataContext() : base(ConfigurationManager.ConnectionStrings["WMSReymonConnectionString2"].ConnectionString, WMSEntitiesDataContext.mappingSource)
        {
        }

        public WMSEntitiesDataContext(string connection) : base(connection, WMSEntitiesDataContext.mappingSource)
        {
        }

        public WMSEntitiesDataContext(IDbConnection connection) : base(connection, WMSEntitiesDataContext.mappingSource)
        {
        }

        public WMSEntitiesDataContext(string connection, MappingSource mappingSource) : base(connection, mappingSource)
        {
        }

        public WMSEntitiesDataContext(IDbConnection connection, MappingSource mappingSource) : base(connection, mappingSource)
        {
        }

        public Table<Models.Tercero> Tercero => GetTable<Models.Tercero>();

    }
}
