using Model;

namespace ViewModel
{
    public delegate string CreateSql(BaseEntity entity);

    public class ChangeEntity
    {
        private BaseEntity entity;
        private CreateSql createSql;

        public ChangeEntity(CreateSql createSql, BaseEntity entity)
        {
            this.createSql = createSql;
            this.entity = entity;
        }

        public BaseEntity Entity
        {
            get { return entity; }
            set { entity = value; }
        }

        public CreateSql CreateSql
        {
            get { return createSql; }
            set { createSql = value; }
        }
    }
}
