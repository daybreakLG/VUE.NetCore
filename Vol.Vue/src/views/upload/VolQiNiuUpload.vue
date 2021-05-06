<template>
  <div class="upload">
    <div id="video_container">
      <div id="pickfiles">
        <el-button style="margin-top: 5px" type="primary" @click="initUploader">上传视频</el-button>
      </div>
      <div>
        <div class="upload_info">
          <b>共{{ fileSize }}MB | 已上传{{ fileLoaded }} | 上传速度{{ fileSpeed }}/s</b>
        </div>
        <div>
          <b>上传进度：{{ filePercent }}%</b>
        </div>
        <button @click="pauseUpload">暂停上传</button>
        <button @click="continueUpload">继续上传</button>
      </div>
    </div>
    <div class="cover-pic" v-if='coverPic'>
      <img :src="coverPic" alt="">
    </div>
  </div>
</template>

<script>
// import { apis, chttp } from '@/libs/interfaces'
//import {		registerUser,getEmailCode	} from '../../asset/js/data-api.js'
//import GetQiniuToken from 'src/api/data-api.js'
//import GetQiniuToken from '@/src/api/data-api'
//import  GetQiniuToken from "@/../src/api/data-api.js";
//import extend from "@/extension/appmanager/game/Game_Currency_Record.js";
// import extend from "./data-api.js";
//import GetQiniuToken from '../..src/api/data-api.js'
//import http from './../../api/http'
//import GetQiniuToken from './../../api/data-api.js'
//import http from '@/../src/api/http.js'
// import GetQiniuToken from './/data-api'
// import GetQiniu from '@data-api.js'

require('qiniu-js/dist/qiniu.min.js')

export default {
  data() {
    return {
      fileSize: 0,
      fileLoaded: 0,
      fileSpeed: 0,
      filePercent: 0,
      uploader: null,
      //token: 'FlOuHhYOGakSvFFka9eBRf5emNuGpEcCEZmtNsLd:rWuXAJpwlsX4yVEilKqN2Rca02Y=:eyJzY29wZSI6InNkLXBhY2thZ2UiLCJkZWFkbGluZSI6MTYxOTcwODI4M30=',
      token: '111FlOuHhYOGakSvFFka9eBRf5emNuGpEcCEZmtNsLd:OqYNo0VITmtVcYJ4qdeLYqXS7bc=:eyJzY29wZSI6InNkLXBhY2thZ2UiLCJkZWFkbGluZSI6MTYyMDM5NzQyOX0=',
      //token: 'FlOuHhYOGakSvFFka9eBRf5emNuGpEcCEZmtNsLd:QNshIbHph3v-8B462GeF6rN2EZc=:eyJzY29wZSI6InNkcmVzLXZpZGVvMTAiLCJkZWFkbGluZSI6MTYyMDI2MTM3MX0=',
      filename: '',
      hash: '',
      resFileName: '',
      coverPic: '',
      phoneType: null
    }
  },
  methods: {
    pauseUpload() {
      this.uploader.stop()
    },
    continueUpload() {
      this.uploader.start()
    },
    toDecimal(size) {
      size = size / 1024 / 1024
      var f = parseFloat(size)
      if (isNaN(f)) {
        return
      }
      f = Math.round(size * 10) / 10
      var s = f.toString()
      var rs = s.indexOf('.')
      if (rs < 0) {
        rs = s.length
        s += '.'
      }
      while (s.length <= rs + 1) {
        s += '0'
      }
      return s
    },
    initUploader() {
      let plupload = window.plupload
      let Qiniu = global.Qiniu
      let _this = this
      // domain为七牛空间对应的域名，选择某个空间后，可通过 空间设置->基本设置->域名设置 查看获取
      let isIphone5 = this.phoneType === '5'
      // uploader为一个plupload对象，继承了所有plupload的方法
      _this.uploader = Qiniu.uploader({
        runtimes: 'html5,flash,html4', // 上传模式，依次退化
        browse_button: 'pickfiles', // 上传选择的点选按钮，必需
        uptoken: this.token, // uptoken是上传凭证，由其他程序生成
        get_new_uptoken: true, // 设置上传文件的时候是否每次都重新获取新的uptoken
        //bucket_name: 'common-web', // 空间名    //
        bucket_name: 'sd-package', // 空间名  
        unique_names: false, // 默认false，key为文件名。若开启该选项，JS-SDK会为每个文件自动生成key（文件名）
        save_key: false, // 默认false。若在服务端生成uptoken的上传策略中指定了sava_key，则开启，SDK在前端将不对key进行任何处理
        //domain: 'http://v10.shenduxuetang.com',
        domain: 'https://package.shenduxuetang.com/', // bucket domain eg:http://qiniu-plupload.qiniudn.com/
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
            this.filename = new Date().getTime()+"/"+file.name;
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
            _this.coverPic = 'https://package.shenduxuetang.com/' + response.key;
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
    getToken(callback) {
      // this.filename = 'webvideo/' + new Date().getTime() + '.mp3'
      // let params = {
      //   filename: this.filename
      // }
      this.http.get('/api/Qiniu/GetUploadToken?bucket=sd-package', {}, "")
        .then(x => {
          if (x.status) {
            this.token = x.data;
          }
        },
        error => {
           // this.loadText = "上传文件";
            //this.loadingStatus = false;
          }
        );
    },
    getPhoneType() {
      // 正则,忽略大小写
      var patternPhone = new RegExp('iphone', 'i')
      var patternAndroid = new RegExp('Android', 'i')
      var userAgent = navigator.userAgent.toLowerCase()
      var isAndroid = patternAndroid.test(userAgent)
      var isIphone = patternPhone.test(userAgent)
      var phoneType = 'phoneType'
      if (isAndroid) {
        var zhCnIndex = userAgent.indexOf('-')
        var spaceIndex = userAgent.indexOf('build', zhCnIndex + 4)
        var fullResult = userAgent.substring(zhCnIndex, spaceIndex)
        phoneType = fullResult.split('')[1]
      } else if (isIphone) {
        // 6   w=375    6plus w=414   5s w=320     5 w=320
        var wigth = window.innerWidth || document.documentElement.clientWidth || document.body.clientWidth
        if (wigth > 400) {
          phoneType = 'iphone6 plus'
        } else if (wigth > 370) {
          phoneType = 'iphone6'
        } else if (wigth > 315) {
          phoneType = '5'
        } else {
          phoneType = 'iphone 4s'
        }
      } else {
        phoneType = '您的设备太先进了'
      }
      return phoneType;
    }
  },
  mounted() {
    this.phoneType = this.getPhoneType()
    this.getToken(() => {
      this.initUploader()
    })
  }
}
</script>
