using BL.Data.DbModels;
using Microsoft.EntityFrameworkCore;

namespace BL.Data.Repositories
{
    public abstract class BaseRepository<DbModel> where DbModel : BaseDbModel
    {
        protected readonly AppDbContext _appDbContext;
        protected readonly DbSet<DbModel> _entities;

        public BaseRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            _entities = appDbContext.Set<DbModel>();
        }

        /// <summary>
        /// Добавляет указанную сущность в хранилище данных и сохраняет изменения.
        /// </summary>
        /// <param name="entity">Сущность, добавляемая в хранилище данных</param>
        public virtual void Add(DbModel entity)
        {
            _entities.Add(entity);
            _appDbContext.SaveChanges();
        }

        /// <summary>
        /// Удаляет указанную сущность из хранилище данных и сохраняет изменения.
        /// </summary>
        /// <param name="entity">Сущность, удаляемая из хранилища данных</param>
        public virtual void Remove(DbModel entity)
        {
            _entities.Remove(entity);
            _appDbContext.SaveChanges();
        }

        /// <summary>
        /// Удаляет указанную сущность из хранилище данных и сохраняет изменения.
        /// </summary>
        /// <param name="entityId">Id сущности, удаляемой из хранилища данных</param>
        public virtual void Remove(int entityId)
        {
            var entity = GetById(entityId);

            if (entity is not null)
            {
                _entities.Remove(entity);
                _appDbContext.SaveChanges();
            }
        }

        /// <summary>
        /// Получить список всех сущностей.
        /// </summary>
        /// <returns>Список сущностей.</returns>
        public virtual List<DbModel> GetAll()
        {
            return _entities.ToList();
        }

        /// <summary>
        /// Получить сущность по id.
        /// </summary>
        /// <param name="entityId">Id сущности.</param>
        /// <returns>Сущности</returns>
        private DbModel? GetById(int entityId)
        {
            return _entities.FirstOrDefault(e => Equals(entityId, e.Id));
        }
    }
}
