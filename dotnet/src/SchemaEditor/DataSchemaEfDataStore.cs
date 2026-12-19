using GeneratedDbContext;
using GeneratedEntities;
using System.Data.Fuse;
using System.Data.Fuse.Ef;
using System.Data.Fuse.Ef.InstanceManagement;

namespace MovieDb {
  public class DataSchemaEfDataStore
    : EfDataStore<DataSchemaDbContext>, IDataSchemaDataStore {
    public DataSchemaEfDataStore(
      IDbContextInstanceProvider contextInstanceProvider
    ) : base(contextInstanceProvider) {
    }

    public IRepository<Person, int> Persons => GetRepository<Person, int>();
    public IRepository<Konto, int> Kontos => GetRepository<Konto, int>();
    public IRepository<Beitragkonto, int> Beitragkontos => GetRepository<Beitragkonto, int>();
    public IRepository<Beitrag, int> Beitrags => GetRepository<Beitrag, int>();
    public IRepository<Land, int> Lands => GetRepository<Land, int>();
  }
}
