using GeneratedEntities;
using System.Data.Fuse;

namespace MovieDb {
  public interface IDataSchemaDataStore {
    public IRepository<Person, int> Persons { get; }
    public IRepository<Konto, int> Kontos { get; }
    public IRepository<Beitragkonto, int> Beitragkontos { get; }
    public IRepository<Beitrag, int> Beitrags { get; }
    public IRepository<Land, int> Lands { get; }
  }
}
