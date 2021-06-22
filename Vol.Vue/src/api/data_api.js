import http from '@/../src/api/http.js'
import url from 'postcss-url';
//require('qiniu-js/dist/qiniu.min.js')
// import 'qiniu-js/dist/qiniu.min.js';
let $vue = null;
let qiniu = {
    init(vue) {
        $vue = vue;
    },
    // GetQiniuToken() {
    //     console.log("123----")
    //     return http.get('/api/Qiniu/GetUploadToken?bucket=bible-sdres-video');
    // },
    GetTokenVideo() {
        let token = $vue.$store.getters.getQiniuSdresvideoToken()
        //ajax.get = function (url, param, success, errror)
        // http.ajax("/api/Qiniu/GetUploadToken?bucket=bible-sdres-video", {}, function (x) {
        //     if (x.status) {
        //         $vue.$store.commit("setQiniuSdresvideoToken", x.data);
        //        //this.$store.commit("setUserInfo", result.data);
        //        return x.data;
        //     }
        // });
        if (token == "") {
            http.get('/api/Qiniu/GetUploadToken?bucket=bible-sdres-video', {async: true}, "")
                .then(x => {
                    if (x.status) {
                        $vue.$store.commit("setQiniuSdresvideoToken", x.data);
                        return x.data;
                    }
                });
        }
        return token;
    },
    GetTokenImage() {
        let token = $vue.$store.getters.getQiniuSdresimageToken();
        if (token == "") {
            http.get('/api/Qiniu/GetUploadToken?bucket=bible-sdres-image', { async: true}, "")
                .then(x => {
                    if (x.status) {
                        $vue.$store.commit("setQiniuSdresimageToken", x.data);
                        return x.data;
                    }
                });
        }
        return token;
    },
    /***
     * 七牛表单上传
     */
    uploader(files, editFormFileds, item, type) {
        let key = files[0].name;
        const formdata = new FormData()
        formdata.append('file', files[0])
        let qiniutoken = "";
        if (qiniutoken == "") {
            qiniu.GetTokenVideo();
            qiniu.GetTokenImage();
        }
        //获取不同空间的token
        switch (type) {
            case "img":
                qiniutoken = $vue.$store.getters.getQiniuSdresimageToken();
                break;
            case "video":
                qiniutoken = $vue.$store.getters.getQiniuSdresvideoToken();
                break;
            default:
                qiniutoken = "";
                break;
        }

        formdata.append('token', qiniutoken)
        if (key !== null && key !== undefined && key !== '') {
            formdata.append('key', key)
        };

        http
            .post("http://upload-z2.qiniup.com/", formdata, true)
            .then(x => {

                $vue.$message.success({ duration: 5, content: "文件上传成功!" });
                // this.editFormFileds.VideoUrl = 'http://video.beixuanzhijia.com/' + x.key;
                switch (type) {
                    case "img":
                        editFormFileds[item] = 'http://img.beixuanzhijia.com/' + x.key;
                        break;
                    case "video":
                        editFormFileds[item] = 'http://video.beixuanzhijia.com/' + x.key;
                        break;
                }
            },
                error => {

                }
            );
    },
    uploaderUrl(files, type) {
        var urls = [];
        files.forEach(fils => {
            let key = fils.name;
            let rul = "";
            const formdata = new FormData()
            formdata.append('file', fils)
            let qiniutoken = "";
            if (qiniutoken == "") {
                qiniu.GetTokenVideo();
                qiniu.GetTokenImage();
            }
            //获取不同空间的token
            switch (type) {
                case "img":
                    qiniutoken = $vue.$store.getters.getQiniuSdresimageToken();

                    break;
                case "video":
                    qiniutoken = $vue.$store.getters.getQiniuSdresvideoToken();
                    break;
                default:
                    qiniutoken = "";
                    break;
            }
            formdata.append('token', qiniutoken)
            if (key !== null && key !== undefined && key !== '') {
                formdata.append('key', key)
            };

            http
                .post("http://upload-z2.qiniup.com/", formdata, true)
                .then(x => {
                    $vue.$message.success({ duration: 5, content: "文件上传成功!" });
                    // this.editFormFileds.VideoUrl = 'http://video.beixuanzhijia.com/' + x.key;
                    switch (type) {
                        case "img":
                            urls.push('http://img.beixuanzhijia.com/' + x.key);
                            break;
                        case "video":
                            urls.push('http://video.beixuanzhijia.com/' + x.key);
                            break;
                    }
                }
                );
        });
        return urls;
    },
    initUploader() {
        let plupload = window.plupload
        let Qiniu = global.Qiniu
        let _this = this
        // domain为七牛空间对应的域名，选择某个空间后，可通过 空间设置->基本设置->域名设置 查看获取
        let isIphone5 = this.phoneType === '5'
        // uploader为一个plupload对象，继承了所有plupload的方法
        Qiniu.uploader({
            runtimes: 'html5,flash,html4', // 上传模式，依次退化
            browse_button: 'pickfiles', // 上传选择的点选按钮，必需
            uptoken: this.token, // uptoken是上传凭证，由其他程序生成
            get_new_uptoken: true, // 设置上传文件的时候是否每次都重新获取新的uptoken
            //bucket_name: 'common-web', // 空间名    //
            bucket_name: 'bible-sdres-video', // 空间名  
            unique_names: false, // 默认false，key为文件名。若开启该选项，JS-SDK会为每个文件自动生成key（文件名）
            save_key: false, // 默认false。若在服务端生成uptoken的上传策略中指定了sava_key，则开启，SDK在前端将不对key进行任何处理
            //domain: 'http://v10.shenduxuetang.com',
            domain: 'https://video.beixuanzhijia.com/', // bucket domain eg:http://qiniu-plupload.qiniudn.com/
            container: 'video_container', // 上传区域DOM ID，默认是browser_button的父元素
            max_file_size: '100mb', // 最大文件体积限制
            dragdrop: false, // 开启可拖曳上传
            drop_element: 'video_container', // 拖曳上传区域元素的ID，拖曳文件或文件夹后可触发上传
            chunk_size: '4mb', // 分块上传时，每块的体积
            max_retries: 3, // 上传失败最大重试次数
            auto_start: true, // 选择文件后自动上传，若关闭需要自己绑定事件触发上传
            multi_selection: !isIphone5,
            init: {
                Key: function (up, files) {
                    _this.filename = files.name;//new Date().getTime() + "/" + 
                    return _this.filename
                },
                FilesAdded: function (up, files) {
                    plupload.each(files, function (file) {
                        // 文件添加进队列后，处理相关的事情
                        console.log('FilesAdded')
                        _this.fileSize = _this.toDecimal(file.size)
                    })
                },
                BeforeUpload: function (up, file) {
                    // console.log('BeforeUpload')
                    //this.filename= file.name;
                    this.filename = new Date().getTime() + "/" + file.name;
                    let params = {
                        filename: this.filename
                    }
                },
                ChunkUploaded: function (up, file, info) {
                    console.log('ChunkUploaded')
                },
                UploadProgress: function (up, file) {
                    // 每个文件上传时，处理相关的事情
                    _this.filePercent = parseInt(file.percent)
                    _this.fileLoaded = plupload.formatSize(file.loaded).toUpperCase()
                    _this.fileSpeed = plupload.formatSize(file.speed).toUpperCase()
                },
                FileUploaded: function (up, file, info) {
                    console.log('FileUploaded')
                    let response = JSON.parse(info.response)
                    _this.hash = response.hash
                    _this.resFileName = response.key
                    _this.coverPic = 'https://img.beixuanzhijia.com/' + response.key;
                },
                Error: function (up, err, errTip) {
                    // 上传出错时，处理相关的事情
                    _this.$toast('Error =')
                    _this.$toast(err)
                    _this.$toast('errTip =')
                    _this.$toast(errTip)
                },
                UploadComplete: function () {
                    // 队列文件处理完毕后，处理相关的事情
                    // _this.$toast('UploadComplete')
                }
            }
        })
    },
    /**
    * @param: fileName - 文件名称
    * @param: 数据返回 1) 无后缀匹配 - false
    * @param: 数据返回 2) 匹配图片 - image
    * @param: 数据返回 3) 匹配 txt - txt
    * @param: 数据返回 4) 匹配 excel - excel
    * @param: 数据返回 5) 匹配 word - word
    * @param: 数据返回 6) 匹配 pdf - pdf
    * @param: 数据返回 7) 匹配 ppt - ppt
    * @param: 数据返回 8) 匹配 视频 - video
    * @param: 数据返回 9) 匹配 音频 - radio
    * @param: 数据返回 10) 其他匹配项 - other
    * @author: ljw
    **/

    matchFileSuffixType(fileName) {
        // 后缀获取
        var suffix = ''
        // 获取类型结果
        var result = ''
        try {
            var flieArr = fileName.name.split('.')
            suffix = flieArr[flieArr.length - 1]
        } catch (err) {
            suffix = ''
        }
        // fileName无后缀返回 false
        if (!suffix) {
            result = false
            return result
        }
        // 图片格式
        var imglist = ['png', 'jpg', 'jpeg', 'bmp', 'gif']
        // 进行图片匹配
        result = imglist.some(function (item) {
            return item == suffix
        })
        if (result) {
            result = 'image'
            return result
        }
        // 匹配txt
        var txtlist = ['txt']
        result = txtlist.some(function (item) {
            return item == suffix
        })
        if (result) {
            result = 'txt'
            return result
        }
        // 匹配 excel
        var excelist = ['xls', 'xlsx']
        result = excelist.some(function (item) {
            return item == suffix
        })
        if (result) {
            result = 'excel'
            return result
        }
        // 匹配 word
        var wordlist = ['doc', 'docx']
        result = wordlist.some(function (item) {
            return item == suffix
        })
        if (result) {
            result = 'word'
            return result
        }
        // 匹配 pdf
        var pdflist = ['pdf']
        result = pdflist.some(function (item) {
            return item == suffix
        })
        if (result) {
            result = 'pdf'
            return result
        }
        // 匹配 ppt
        var pptlist = ['ppt']
        result = pptlist.some(function (item) {
            return item == suffix
        })
        if (result) {
            result = 'ppt'
            return result
        }
        // 匹配 视频
        var videolist = ['mp4', 'm2v', 'mkv']
        result = videolist.some(function (item) {
            return item == suffix
        })
        if (result) {
            result = 'video'
            return result
        }
        // 匹配 音频
        var radiolist = ['mp3', 'wav', 'wmv']
        result = radiolist.some(function (item) {
            return item == suffix
        })
        if (result) {
            result = 'radio'
            return result
        }
        // 其他 文件类型
        result = 'other'
        return result
    },
    /**
     * @param {*} f  input文件数组  这应该传入form表单待优化
     * @param {*} token  token
     * @param {*} key  用来设置上传文件名称，不传会用图片md5
     * @param {*} cb 回调
     */
    imgUpdate(f, token, key, cb) {
        let _arr = []
        for (let i = 0; i < f.length; i++) {
            update(f[i], token, key, function (res) {
                _arr.push(res);
                if (_arr.length == f.length) {
                    cb(_arr)
                }
            })
        }
    },
    update(f, token, key, cb) {
        console.log(f)
        var Qiniu_UploadUrl = "http://upload-z2.qiniup.com/";
        var xhr = new XMLHttpRequest();
        xhr.open('POST', Qiniu_UploadUrl, true);
        var formData, startDate;
        formData = new FormData();
        if (key !== null && key !== undefined && key !== '') {
            formData.append('key', key)
        };
        formData.append('token', token);
        formData.append('file', f);
        var taking;
        xhr.onreadystatechange = function (response) {
            console.log(xhr)
            if (xhr.readyState == 4 && xhr.status == 200 && xhr.responseText != "") {
                var blkRet = JSON.parse(xhr.responseText);
                if (cb) {
                    cb(blkRet)
                }
            }
        };
        xhr.send(formData);
    }
    // return this.http.get('/api/Qiniu/GetUploadToken?bucket=sd-package', {}, "")
    // .then(x => {
    //   if (x.status) {
    //     this.token = x.data;
    //   }
    // },
    // error => {
    //    // this.loadText = "上传文件";
    //     //this.loadingStatus = false;
    //   }
    // );
};

export default qiniu