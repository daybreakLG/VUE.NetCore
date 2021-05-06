import http from '@/../src/api/http.js'

export const GetQiniuToken = (data) => {
    // return axios({
    // 	url: '/api/Sys_User/login',
    // 	method: 'post',
    // 	data
    // }); 
    return http.post('/api/Qiniu/GetUploadToken', forms, this.autoUpload ? "正在上传文件" : "")
        .then(x => {
            // this.$refs.uploadFile.clearFiles();
            this.loadingStatus = false;
            this.loadText = "上传文件";
            if (!this.uploadAfter(x, this.files)) {
                this.changed = false;
                return;
            } else {
                this.changed = true;
            }
            this.$Message.success({ duration: 5, content: x.message });
            this.changed = x.status;
            if (!x.status) {
                // this.files = null;
                return;
            }
            if (!this.append) {
                this.fileInfo.splice(0);
            }
            this.files.forEach(file => {
                this.fileInfo.push({ name: file.name, path: x.data });//+ file.name
            });
            // if (this.clear) {
            this.clearFiles();
            // }
        },
            error => {
                this.loadText = "上传文件";
                this.loadingStatus = false;
            }
        );
}


//export { formFileds1, formRules1, formFileds2, formRules2 }