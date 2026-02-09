export default interface PaginationPropsModel {
  currentPage: number;
  changePage: (pageNumber: number) => void;
  totalElementsCount: number;
  pageSize: number;
}