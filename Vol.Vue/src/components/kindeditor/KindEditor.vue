<template>
  <div class="kindeditor">
    <div>
      <VolBox icon="ios-chatbubbles" :model.sync="uploadModel" title="图片上传" :height="180" :width="520" :padding="15">
        <!-- :img="true"
          :file="true"
        :excel="true"-->
        <VolUpload
          style="text-align: center; border: 1px dotted #FF9800;padding: 20px;"
          :autoUpload="false"
          :multiple="true"
          :url="UploadImgUrl"
          :max-file="uploadCount"
          :upload-after="uploadAfter"
          :upload-before="uploadBefore"
        ></VolUpload>
      </VolBox>
    </div>
    <!-- <Button type="info" @click="appendContent()">插入内容</Button> -->
    <textarea :height="height" :width="width" :id="id" name="content" v-model="outContent"></textarea>
  </div>
</template>

<script>
import '@/../static/kindeditor/themes/default/default.css';
//import "@/../static/kindeditor/kindeditor-all-min.js";
//import '@/../static/kindeditor/kindeditor-all.js';
import '@/../static/kindeditor/kindeditor-all.js';
import '@/../static/kindeditor/lang/zh-CN.js';

// import { apis, chttp } from '@/libs/interfaces'
// require('qiniu-js/dist/qiniu.min.js')
// import GetQiniuToken from "@/api/data-api";

let $this; 
export default {
  components: {
    VolBox: () => import('@/components/basic/VolBox.vue'),
    VolUpload: () => import('@/components/basic/VolUpload.vue'),
    //GetQiniuToken
  },
  name: 'kindeditor',
  data() {
    return {
      uploadModel: false,
      id: 'vue-kind' + ~~(Math.random() * 1000),
      editor: null,
      outContent: this.content,
    };
  },
  props: {
    UploadImgUrl: {
      //上传图片的url
      type: String,
      default: '',
    },
    upload:{ //上传方法
      type:Function,
      default:(file)=>{

      }
    },
    uploadCount: {
      //最多可以上传(图片)的数量
      type: Number,
      default: 3,
    },
    content: {
      type: String,
      default: '',
    },
    // id: {
    //   type: String,
    //   required: true
    // },
    width: {
      type: String,
      default: '100%',
    },
    height: {
      type: String,
      default: '500px',
    },
    minWidth: {
      type: Number,
      default: 650,
    },
    minHeight: {
      type: Number,
      default: 100,
    },
    items: {
      type: Array,
      default: function () {
        return [
          'source',
          '|',
          'undo',
          'redo',
          '|',
          'preview',
          'print',
          'template',
          'code',
          'cut',
          'copy',
          'paste',
          'plainpaste',
          'wordpaste',
          '|',
          'justifyleft',
          'justifycenter',
          'justifyright',
          'justifyfull',
          'insertorderedlist',
          'insertunorderedlist',
          'indent',
          'outdent',
          'subscript',
          'superscript',
          'clearhtml',
          'quickformat',
          'selectall',
          '|',
          'fullscreen',
          '/',
          'formatblock',
          'fontname',
          'fontsize',
          '|',
          'forecolor',
          'hilitecolor',
          'bold',
          'italic',
          'underline',
          'strikethrough',
          'lineheight',
          'removeformat',
          '|',
          //'diy_video',
          'htmlfvideo',
          'image',
          //"multiimage",
          'flash',
          'media',
          'insertfile',
          'table',
          'hr',
          'emoticons',
          'baidumap',
          'pagebreak',
          'anchor',
          'link',
          'unlink',
          '|',
          'vue-img',
          //"vue-video"
          //"about"
        ];
      },
    },
    noDisableItems: {
      type: Array,
      default: function () {
        return ['source', 'fullscreen'];
      },
    },
    filterMode: {
      type: Boolean,
      default: false,
    },
    htmlTags: {
      type: Object,
      default: function () {
        return {
          font: ['color', 'size', 'face', '.background-color'],
          span: ['style'],
          div: ['class', 'align', 'style'],
          table: ['class', 'border', 'cellspacing', 'cellpadding', 'width', 'height', 'align', 'style'],
          'td,th': ['class', 'align', 'valign', 'width', 'height', 'colspan', 'rowspan', 'bgcolor', 'style'],
          a: ['class', 'href', 'target', 'name', 'style'],
          embed: ['src', 'width', 'height', 'type', 'loop', 'autostart', 'quality', 'style', 'align', 'allowscriptaccess', '/'],
          img: ['src', 'width', 'height', 'border', 'alt', 'title', 'align', 'style', '/'],
          video : ['src', 'type', 'width','height','autostart','loop'],
          hr: ['class', '/'],
          br: ['/'],
          'p,ol,ul,li,blockquote,h1,h2,h3,h4,h5,h6': ['align', 'style'],
          'tbody,tr,strong,b,sub,sup,em,i,u,strike': [],
        };
      },
    },
    wellFormatMode: {
      type: Boolean,
      default: true,
    },
    resizeType: {
      type: Number,
      default: 2,
    },
    themeType: {
      type: String,
      default: 'default',
    },
    langType: {
      type: String,
      default: 'zh_CN',
    },
    designMode: {
      type: Boolean,
      default: true,
    },
    fullscreenMode: {
      type: Boolean,
      default: false,
    },
    basePath: {
      type: String,
    },
    themesPath: {
      type: String,
    },
    pluginsPath: {
      type: String,
      default: '',
    },
    langPath: {
      type: String,
    },
    minChangeSize: {
      type: Number,
      default: 5,
    },
    loadStyleMode: {
      type: Boolean,
      default: true,
    },
    urlType: {
      type: String,
      default: '',
    },
    newlineTag: {
      type: String,
      default: 'p',
    },
    pasteType: {
      type: Number,
      default: 2,
    },
    dialogAlignType: {
      type: String,
      default: 'page',
    },
    shadowMode: {
      type: Boolean,
      default: true,
    },
    zIndex: {
      type: Number,
      default: 811213,
    },
    useContextmenu: {
      type: Boolean,
      default: true,
    },
    syncType: {
      type: String,
      default: 'form',
    },
    indentChar: {
      type: String,
      default: '\t',
    },
    cssPath: {
      type: [String, Array],
    },
    cssData: {
      type: String,
    },
    bodyClass: {
      type: String,
      default: 'ke-content',
    },
    colorTable: {
      type: Array,
    },
    afterCreate: {
      type: Function,
    },
    afterChange: {
      type: Function,
    },
    afterTab: {
      type: Function,
    },
    afterFocus: {
      type: Function,
    },
    afterBlur: {
      type: Function,
    },
    afterUpload: {
      type: Function,
    },
    uploadJson: {
      type: String,
    },
    fileManagerJson: {
      type: Function,
    },
    allowPreviewEmoticons: {
      type: Boolean,
      default: true,
    },
    allowImageUpload: {
      type: Boolean,
      default: true,
    },
    allowFlashUpload: {
      type: Boolean,
      default: true,
    },
    allowMediaUpload: {
      type: Boolean,
      default: true,
    },
    allowFileUpload: {
      type: Boolean,
      default: true,
    },
    allowFileManager: {
      type: Boolean,
      default: false,
    },
    fontSizeTable: {
      type: Array,
      default: function () {
        return ['9px', '10px', '12px', '14px', '16px', '18px', '24px', '32px'];
      },
    },
    imageTabIndex: {
      type: Number,
      default: 0,
    },
    formatUploadUrl: {
      type: Boolean,
      default: true,
    },
    fullscreenShortcut: {
      type: Boolean,
      default: false,
    },
    extraFileUploadParams: {
      type: Array,
      default: function () {
        return [];
      },
    },
    filePostName: {
      type: String,
      default: 'imgFile',
    },
    fillDescAfterUploadImage: {
      type: Boolean,
      default: false,
    },
    afterSelectFile: {
      type: Function,
    },
    pagebreakHtml: {
      type: String,
      default: '<hr style=”page-break-after: always;” class=”ke-pagebreak” />',
    },
    allowImageRemote: {
      type: Boolean,
      default: true,
    },
    autoHeightMode: {
      type: Boolean,
      default: false,
    },
    fixToolBar: {
      type: Boolean,
      default: false,
    },
    tabIndex: {
      type: Number,
    },
  },
  watch: {
    content(val) {
      this.editor && val !== this.outContent && this.editor.html(val);
    },
    outContent(val) {
      this.$emit('update:content', val);
      this.$emit('on-content-change', val);
    },
  },
  methods: {
    uploadBefore(files) {
      //let urls = this.dataapi.uploaderUrl(files, "img");
      //this.dataapi.uploader(files,,,"img")
      // debugger
      // //alert(1);
      // var url="/api/Qiniu/GetUploadToken?bucket=sdres-video10";
      // this.http.get(url, {}, true)
      //     .then((result) => {
      //         // if(result.status){
      //         //      this.$store.commit("setUserInfo", result.data);
      //         // }
      //          if (!result.status) {
      //             this.loading = false;
      //             this.getVierificationCode();
      //             return this.$Message.error(result.message);
      //           }
      //           this.$store.commit("setQiniuToken", result.data);
      //     });
      //  if (!result.status) {
      //     return;
      //   }
      //   let urls = files.map((x, i) => {
      //     if (x.name.indexOf('https') > -1) {

      //     } else {
      //       //return (`<img class="editor-img" src="` + (result.data.indexOf('http')>-1? result.data: (this.http.ipAddress + result.data + x.name)) + `"/>`  );
      //       return this.formatHtml(x, i, null, result.data);
      //     }
      //   });
      //this.formatHtml(x, null, result.data);
      files.forEach((file) => {
        let extType = this.dataapi.matchFileSuffixType(file);
        let key = file.name;
        const formdata = new FormData();
        formdata.append('file', file);
        let qiniutoken = '';
        // if (qiniutoken == '') {
        //   this.dataapi.GetTokenVideo();
        //   this.dataapi.GetTokenImage();
        // }
        //获取不同空间的token
        switch (extType) {
          case 'image':
            qiniutoken = this.$store.getters.getQiniuSdresimageToken();
            break;
          case 'video':
            qiniutoken = this.$store.getters.getQiniuSdresvideoToken();
            break;
          default:
            qiniutoken = '';
            break;
        }
        formdata.append('token', qiniutoken);
        if (key !== null && key !== undefined && key !== '') {
          formdata.append('key', key);
        }

        this.http.post('http://upload-z2.qiniup.com/', formdata, true).then((x) => {
          this.$message.success({ duration: 5, content: '文件上传成功!' });
          let htmlcontrol = '';
          // this.editFormFileds.VideoUrl = 'http://video.beixuanzhijia.com/' + x.key;
          switch (extType) {
            case 'image':
              //urls.push('http://img.beixuanzhijia.com/' + x.key);
              //url = 'http://img.beixuanzhijia.com/' + x.key;
              htmlcontrol = `<img class="editor-img" src="` + ('http://img.beixuanzhijia.com/' + x.key) + `"/>`;
              this.editor.insertHtml(htmlcontrol + '<br/>');
              break;
            case 'video':
              //urls.push('http://video.beixuanzhijia.com/' + x.key);
              //url = 'http://video.beixuanzhijia.com/' + x.key
                let param =  'http://video.beixuanzhijia.com/' + x.key ;
                this.http.get("/api/Qiniu/GetVideoPlay?url=" + param, {})
                .then(res => {
                    htmlcontrol = '<div style="text-align: left;z-index:999;" ><video src="' +  res.data + '" controls="controls"></video></div>';
                    this.editor.insertHtml(htmlcontrol + '<br/>');
                });
              break;
          }
         
        });
      });
      //var ruls= this.formatHtml(files);
      //this.editor.insertHtml(urls.join("<br/>"));
      this.uploadModel = false;
      //上传前,建议上传至第三方进行存储
      return false;
    },
    uploadAfter(result, files) {
      if (!result.status) {
        return;
      }
      let urls = files.map((x, i) => {
        if (x.name.indexOf('https') > -1) {
        } else {
          //return (`<img class="editor-img" src="` + (result.data.indexOf('http')>-1? result.data: (this.http.ipAddress + result.data + x.name)) + `"/>`  );
          return this.formatHtml(x, i, null, result.data);
        }
      });
      //this.formatHtml(x, null, result.data);

      //var ruls= this.formatHtml(files);
      this.editor.insertHtml(urls.join('<br/>'));
      this.uploadModel = false;
    },
    formatHtml(file, index, checkFileType, urls) {
      if (urls && urls instanceof Array) {
        var html = '';
        // urls.forEach(s => {
        //   html += this.getHtml(file, checkFileType, s);
        // })
        html += this.getHtml(file, checkFileType, urls[index]);
        return html;
      } else {
        return this.getHtml(file, checkFileType, urls);
      }
      // let format = file.name .split(".") .pop()  .toLocaleLowerCase() || "";
      // if ( checkFileType && !(checkFileType instanceof Array) &&   checkFileType != "img" &&    checkFileType != "excel"  ) {
      //   if (checkFileType.indexOf(format) > -1) {
      //     return true;
      //   } else {
      //     return false;
      //   }
      // }

      // if (checkFileType == "img" || ["gif", "jpg", "jpeg", "png", "bmp", "webp"].indexOf(format) > -1      ) {
      //     return (`<img class="editor-img" src="` + (url.indexOf('http')>-1? url: (this.http.ipAddress +url + file.name)) + `"/>`  );
      // }
      // if (["mp4", "m3u8", "rmvb", "avi", "swf", "3gp", "mkv", "flv"].indexOf(format) > -1) {
      //   return(`<video src="` + (url.indexOf('http')>-1? url: (this.http.ipAddress + url + file.name)) + `" controls="controls">您的浏览器不支持 video 标签。 </video>`);
      // }
      // if (["mp3", "wav", "wma", "ogg", "aac", "flac"].indexOf(format) > -1) {
      //   //fileIcon = "ios-musical-notes";
      //   return(`<video src="` + (url.indexOf('http')>-1? url: (this.http.ipAddress + url + file.name)) + `" controls="controls">您的浏览器不支持 video 标签。 </video>`);
      // }
    },
    getHtml(file, checkFileType, url) {
      let format = file.name.split('.').pop().toLocaleLowerCase() || '';
      if (checkFileType && !(checkFileType instanceof Array) && checkFileType != 'img' && checkFileType != 'excel') {
        if (checkFileType.indexOf(format) > -1) {
          return true;
        } else {
          return false;
        }
      }

      if (checkFileType == 'img' || ['gif', 'jpg', 'jpeg', 'png', 'bmp', 'webp'].indexOf(format) > -1) {
        return `<img class="editor-img" src="` + (url.indexOf('http') > -1 ? url : this.http.ipAddress + url + file.name) + `"/>`;
      }
      if (['mp4', 'm3u8', 'rmvb', 'avi', 'swf', '3gp', 'mkv', 'flv'].indexOf(format) > -1) {
        return (`<video src="` + (url.indexOf('http') > -1 ? url : this.http.ipAddress + url + file.name) +
          `" controls="controls">您的浏览器不支持 video 标签。 </video>`
        );
      }
      if (['mp3', 'wav', 'wma', 'ogg', 'aac', 'flac'].indexOf(format) > -1) {
        //fileIcon = "ios-musical-notes";
        return (
          `<video src="` +
          (url.indexOf('http') > -1 ? url : this.http.ipAddress + url + file.name) +
          `" controls="controls">您的浏览器不支持 video 标签。 </video>`
        );
      }
    },
    getContent() {
      return this.outContent;
    },
    setContent(content) {
      //设置内容
      this.outContent = content || '';
      this.editor.html(this.outContent);
    },
    appendContent(htmlContent) {
      //kindEditor中当前光标的位置插入内容
      var startOffset = this.editor.cmd.range.startOffset;
      this.editor.insertHtml(htmlContent);
    },
  },
  mounted() {
    $this = this;
    KindEditor.plugin('vue-img', function (K) {
      var editor = this,
        name = 'vue-img';
      // 点击图标时执行
      editor.clickToolbar(name, function () {
        $this.uploadModel = true;
      });
    });

    KindEditor.lang({
      'vue-img': '上传图片',
    });
    KindEditor.plugin('vue-video', function (K) {
      var editor = this,
        name = 'vue-video';
      // 点击图标时执行
      editor.clickToolbar(name, function () {
        $this.uploadModel = true;
      });
    });

    // KindEditor.lang({
    //   "vue-video": "上传视频"
    // });

    var _this = this;
    _this.editor = window.KindEditor.create('#' + this.id, {
      width: _this.width,
      height: _this.height,
      minWidth: _this.minWidth,
      minHeight: _this.minHeight,
      items: _this.items,
      noDisableItems: _this.noDisableItems,
      filterMode: _this.filterMode,
      htmlTags: _this.htmlTags,
      wellFormatMode: _this.wellFormatMode,
      resizeType: _this.resizeType,
      themeType: _this.themeType,
      langType: _this.langType,
      designMode: _this.designMode,
      fullscreenMode: _this.fullscreenMode,
      basePath: _this.basePath,
      themesPath: _this.cssPath,
      pluginsPath: 'static/kindeditor/plugins/', // _this.pluginsPath,
      langPath: _this.langPath,
      minChangeSize: _this.minChangeSize,
      loadStyleMode: _this.loadStyleMode,
      urlType: _this.urlType,
      newlineTag: _this.newlineTag,
      pasteType: _this.pasteType,
      dialogAlignType: _this.dialogAlignType,
      shadowMode: _this.shadowMode,
      zIndex: _this.zIndex,
      useContextmenu: _this.useContextmenu,
      syncType: _this.syncType,
      indentChar: _this.indentChar,
      cssPath: _this.cssPath,
      cssData: _this.cssData,
      bodyClass: _this.bodyClass,
      colorTable: _this.colorTable,
      afterCreate: _this.afterCreate,
      afterChange: function () {
        _this.afterChange;
        _this.outContent = this.html();
      },
      afterTab: _this.afterTab,
      afterFocus: _this.afterFocus,
      afterBlur: _this.afterBlur,
      afterUpload: _this.afterUpload,
      uploadJson: _this.uploadJson,
      fileManagerJson: _this.fileManagerJson,
      allowPreviewEmoticons: _this.allowPreviewEmoticons,
      allowImageUpload: _this.allowImageUpload,
      allowFlashUpload: _this.allowFlashUpload,
      allowMediaUpload: _this.allowMediaUpload,
      allowFileUpload: _this.allowFileUpload,
      allowFileManager: _this.allowFileManager,
      fontSizeTable: _this.fontSizeTable,
      imageTabIndex: _this.imageTabIndex,
      formatUploadUrl: _this.formatUploadUrl,
      fullscreenShortcut: _this.fullscreenShortcut,
      extraFileUploadParams: _this.extraFileUploadParams,
      filePostName: _this.filePostName,
      fillDescAfterUploadImage: _this.fillDescAfterUploadImage,
      afterSelectFile: _this.afterSelectFile,
      pagebreakHtml: _this.pagebreakHtml,
      allowImageRemote: _this.allowImageRemote,
      autoHeightMode: _this.autoHeightMode,
      fixToolBar: _this.fixToolBar,
      tabIndex: _this.tabIndex,
    });
  
    //获取七牛
    this.dataapi.GetTokenVideo();
    this.dataapi.GetTokenImage();
       
  }
};
</script>

<style>
.ke-icon-vue-img {
  background-image: url(/../static/kindeditor/themes/default/default.png);
  background-position: 0px -496px;
  width: 16px;
  height: 16px;
}
.ke-icon-vue-video {
  background-image: url(/../static/kindeditor/themes/default/default.png);
  background-position: 0px -496px;
  width: 16px;
  height: 16px;
}
</style>
