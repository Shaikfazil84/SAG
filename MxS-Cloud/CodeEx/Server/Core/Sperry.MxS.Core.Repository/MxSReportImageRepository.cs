//using System;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Collections.Generic;
//using Sperry.MxS.Cloud.Core.Common.Models.CustomerReports;
//using Sperry.MxS.Cloud.Core.Common.Interfaces.Repositories;

//namespace Sperry.MxS.Core.Repository
//{
//    public class MxSReportImageRepository : IMxSCustomerReportImageRepository
//    {
//        private readonly IMxSCustomerReportRepository _customerReportRepository;
//        public MxSReportImageRepository()
//        {

//        }

//        public MxSReportImageRepository(IMxSCustomerReportRepository repository)
//        {
//            this._customerReportRepository = repository;
//        }
//        public DirectoryInfo LocalStore { get; private set; }
//        public string StoreId { get; private set; }


//        public IEnumerable<FileInfo> GetAll()
//        {
//            SetImageStore(Convert.ToString(new Guid(StoreId)));
//            return LocalStore.GetFiles();
//        }


//        public bool Initialize(string storeId, string storePath = null)
//        {
//            if (SetImageStore(storeId, storePath))
//            {
//                StoreId = storeId;
//                GetAllImageForStore(storeId);

//                return true;
//            }
//            return false;
//        }
//        private bool SetImageStore(String storeId, string storePath = null)
//        {
//            bool isStoreInitialized = false;
//            if (string.IsNullOrWhiteSpace(storePath))
//            {
//                string appDataPath = AppDomain.CurrentDomain.BaseDirectory;
//                storePath = string.Format(@"{0}\MaxSurvey\{1}\ImageStore\", appDataPath, storeId);
//            }
//            else
//            {
//                storePath = string.Format(@"{0}\MaxSurvey\ImageStore\", storePath, storeId);
//            }
//            try
//            {
//                if (!Directory.Exists(storePath))
//                {
//                    LocalStore = Directory.CreateDirectory(storePath);
//                }
//                else
//                {
//                    LocalStore = new DirectoryInfo(storePath);
//                }
//                isStoreInitialized = true;
//            }
//            catch (Exception)
//            {
//                // log here
//                string tempPath = Path.GetTempPath();
//                isStoreInitialized = SetImageStore(storeId, tempPath);
//            }
//            return isStoreInitialized;
//        }
//        private void GetAllImageForStore(string storeId)
//        {
//            List<CustomerImages> images = _customerReportRepository.GetAllImage(storeId);

//            if (images != null && images.Any())
//            {
//                foreach (var image in images)
//                {
//                    string fileName = image.FileName.IndexOf('.') < 0 ? image.FileName + image.ContentType : image.FileName;
//                    string imagePath = Path.Combine(LocalStore.FullName, fileName);
//                    File.WriteAllBytes(imagePath, image.Data);
//                }
//            }
//        }
//        public void Clear(Guid storeId)
//        {
//            string parent = Directory.GetParent(LocalStore.FullName).FullName;
//            DeleteDirectory(parent, true);
//        }
//        private bool DeleteDirectory(string folderPath, bool recursive)
//        {
//            if (!Directory.Exists(folderPath))
//                return false;
//            foreach (string file in Directory.GetFiles(folderPath))
//            {
//                File.Delete(file);
//            }

//            if (recursive)
//            {
//                foreach (string dir in Directory.GetDirectories(folderPath))
//                {
//                    DeleteDirectory(dir, recursive);
//                }
//            }
//            Directory.Delete(folderPath);
//            return true;
//        }
//    }

//}
