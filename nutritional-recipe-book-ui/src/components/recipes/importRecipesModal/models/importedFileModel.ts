export default class ImportedFileModel {
  file: File | null;

  constructor(file: File | null = null) {
    this.file = file;
  }
}