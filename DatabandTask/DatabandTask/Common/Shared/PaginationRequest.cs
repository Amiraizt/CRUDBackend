namespace DatabandTask.Common.Shared
{
    public class PaginationRequest
    {
        private int initPageNum = 1;  
        private int initPageSize = 10; 

        public int PageNumber
        {
            get => initPageNum;
            set => initPageNum = (value <= 0) ? 1 : value;
        }

        public int PageSize
        {
            get => initPageSize;
            set => initPageSize = (value <= 0) ? 10 : value;
        }
    }
}
