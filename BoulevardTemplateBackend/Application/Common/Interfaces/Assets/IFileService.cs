using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.Assets;

namespace Application.Common.Interfaces.Assets
{
    public interface IFileService
    {
        // method to upload logo or post and return the path of it, it is general interface used to deal with any type of file
        // but we use it here to deal with photos
        /// <summary>
        /// upload logo or post (image) and return the path of it, it is general interface used to deal with any type of file 
        /// </summary>
        /// <param name="file">The file we want to upload </param>
        /// <returns>The path of the file on server</returns>
        Task<string> UploadFileAsync(FileDto file);
        // method to delete old logo if user upload new logo in updating process
        /// <summary>
        /// Delete specific file from server
        /// </summary>
        /// <param name="filePath">The path of the file we want to delete</param>
        /// <returns></returns>
        Task DeleteFileAsync(string filePath);
        // method to retrieve file
        /// <summary>
        /// retrieve specific file from server
        /// </summary>
        /// <param name="filePath">The path of the file we want to retrieve</param>
        /// <returns></returns>
        Task<FileDownloadResult> GetFileAsync(string filePath);
    }

}
