'use strict'
const path = require('path')
const utils = require('./utils')
const webpack = require('webpack')
const config = require('../config')
const merge = require('webpack-merge')
const baseWebpackConfig = require('./webpack.base.conf')
const CopyWebpackPlugin = require('copy-webpack-plugin')
const HtmlWebpackPlugin = require('html-webpack-plugin')
const ExtractTextPlugin = require('extract-text-webpack-plugin')
const OptimizeCSSPlugin = require('optimize-css-assets-webpack-plugin')
 const UglifyJsPlugin = require('uglifyjs-webpack-plugin')

// 默认情况下 webpack 使用 UglifyJS 插件进行代码压缩，但由于其采用单线程压缩，速度很慢。
// 我们可以改用 webpack-parallel-uglify-plugin 插件，它可以并行运行 UglifyJS 插件，从而更加充分、合理的使用 CPU 资源，从而大大减少构建时间。
// const ParallelUglifyPlugin = require('webpack-parallel-uglify-plugin');
const prod_version = new Date().getTime(); 
const env = process.env.NODE_ENV === 'testing'
  ? require('../config/test.env')
  : require('../config/prod.env')

const webpackConfig = merge(baseWebpackConfig, {
  module: {
    rules: utils.styleLoaders({
      sourceMap: config.build.productionSourceMap,
      extract: true,
      usePostCSS: true
    })
  },
  devtool: config.build.productionSourceMap ? config.build.devtool : false,
  // output: {
  //   path: config.build.assetsRoot,
  //   filename: utils.assetsPath('js/[name].[chunkhash].js'),
  //   chunkFilename: utils.assetsPath('js/[id].[chunkhash].js')
  // },
  output: {
    path: config.build.assetsRoot,
    filename: utils.assetsPath('js/[name].[chunkhash].' + prod_version + '.js'),
    chunkFilename: utils.assetsPath('js/[id].[chunkhash].' + prod_version + '.js')
  },
  plugins: [
    // http://vuejs.github.io/vue-loader/en/workflow/production.html
    new webpack.DefinePlugin({
      'process.env': env
    }),
    new UglifyJsPlugin({
      uglifyOptions: {
        compress: {
          warnings: false,
          // =====以下是新增的=====
          drop_console: true, // 删除页面中的 console.log
          pure_funcs: ['console.log']
          // =====以上是新增的=====
        }
      },
      sourceMap: false,//config.build.productionSourceMap,
      parallel: true
    }),

     // 使用 ParallelUglifyPlugin 并行压缩输出JS代码
    //  new ParallelUglifyPlugin({
    //   cacheDir: '.cache/',
    //   // 传递给 UglifyJS的参数如下：
    //   uglifyJS: {
    //     output: {
    //       /*
    //        是否输出可读性较强的代码，即会保留空格和制表符，默认为输出，为了达到更好的压缩效果，
    //        可以设置为false
    //       */
    //       beautify: false,
    //       /*
    //        是否保留代码中的注释，默认为保留，为了达到更好的压缩效果，可以设置为false
    //       */
    //       comments: false
    //     },
    //      /*
    //        是否在UglifyJS删除没有用到的代码时输出警告信息，默认为输出，可以设置为false关闭这些作用
    //        不大的警告
    //       */
    //     warnings: false,
    //     compress: {
    //       /*
    //        是否删除代码中所有的console语句，默认为不删除，开启后，会删除所有的console语句
    //       */
    //       drop_console: true, 
    //       /*
    //        是否内嵌虽然已经定义了，但是只用到一次的变量，比如将 var x = 1; y = x, 转换成 y = 5, 默认为不
    //        转换，为了达到更好的压缩效果，可以设置为false
    //       */
    //       collapse_vars: true,

    //       /*
    //        是否提取出现了多次但是没有定义成变量去引用的静态值，比如将 x = 'xxx'; y = 'xxx'  转换成
    //        var a = 'xxxx'; x = a; y = a; 默认为不转换，为了达到更好的压缩效果，可以设置为false
    //       */
    //       reduce_vars: true
    //     }
    //   }
    // }),
    // extract css into its own file
    new ExtractTextPlugin({
      filename: utils.assetsPath('css/[name].[contenthash].css'),
      // Setting the following option to `false` will not extract CSS from codesplit chunks.
      // Their CSS will instead be inserted dynamically with style-loader when the codesplit chunk has been loaded by webpack.
      // It's currently set to `true` because we are seeing that sourcemaps are included in the codesplit bundle as well when it's `false`, 
      // increasing file size: https://github.com/vuejs-templates/webpack/issues/1110
      allChunks: true,
    }),
    // Compress extracted CSS. We are using this plugin so that possible
    // duplicated CSS from different components can be deduped.
    new OptimizeCSSPlugin({
      cssProcessorOptions: config.build.productionSourceMap
        ? { safe: true, map: { inline: false } }
        : { safe: true }
    }),
    // generate dist index.html with correct asset hash for caching.
    // you can customize output by editing /index.html
    // see https://github.com/ampedandwired/html-webpack-plugin
    new HtmlWebpackPlugin({
      filename: process.env.NODE_ENV === 'testing'
        ? 'index.html'
        : config.build.index,
      template: 'index.html',
      inject: true,
      favicon:'src/assets/imgs/favicon.ico',
      minify: {
        removeComments: true,
        collapseWhitespace: true,
        removeAttributeQuotes: true
        // more options:
        // https://github.com/kangax/html-minifier#options-quick-reference
      },
      // necessary to consistently work with multiple chunks via CommonsChunkPlugin
      chunksSortMode: 'dependency',
         // ===========以下是新增的===============
      cdnConfig: utils.cdnConfig, // cdn配置
      isExternalJs: utils.isExternalJs //是否加载js，prod下默认加载
    }),
    // keep module.id stable when vendor modules does not change
    new webpack.HashedModuleIdsPlugin(),
    // enable scope hoisting
    new webpack.optimize.ModuleConcatenationPlugin(),
    // split vendor js into its own file
    new webpack.optimize.CommonsChunkPlugin({
      name: 'vendor',
      minChunks (module) {
        // any required modules inside node_modules are extracted to vendor
        return (
          module.resource &&
          /\.js$/.test(module.resource) &&
          module.resource.indexOf(
            path.join(__dirname, '../node_modules')
          ) === 0
        )
      }
    }),
    // extract webpack runtime and module manifest to its own file in order to
    // prevent vendor hash from being updated whenever app bundle is updated
    new webpack.optimize.CommonsChunkPlugin({
      name: 'manifest',
      minChunks: Infinity
    }),
    // This instance extracts shared chunks from code splitted chunks and bundles them
    // in a separate chunk, similar to the vendor chunk
    // see: https://webpack.js.org/plugins/commons-chunk-plugin/#extra-async-commons-chunk
    new webpack.optimize.CommonsChunkPlugin({
      name: 'app',
      async: 'vendor-async',
      children: true,
      minChunks: 3
    }),

    // copy custom static assets
    new CopyWebpackPlugin([
      {
        from: path.resolve(__dirname, '../static'),
        to: config.build.assetsSubDirectory,
        ignore: ['.*']
      }
    ])
  ]
})

if (config.build.productionGzip) {
  const CompressionWebpackPlugin = require('compression-webpack-plugin')

  webpackConfig.plugins.push(
    new CompressionWebpackPlugin({
      asset: '[path].gz[query]',
      algorithm: 'gzip',
      test: new RegExp(
        '\\.(' +
        config.build.productionGzipExtensions.join('|') +
        ')$'
      ),
      threshold: 10240,
      minRatio: 0.8
    })
  )
}

if (config.build.bundleAnalyzerReport) {
  const BundleAnalyzerPlugin = require('webpack-bundle-analyzer').BundleAnalyzerPlugin
  //  {
  //   // js打包编译后的文件名称【模块名称.时间戳】
  //   output: {
  //       filename: `[name].${timestamp}.js`,
  //       chunkFilename: `[name].${timestamp}.js`
  //   },
  //   plugins: [new CompressionPlugin({
  //       test: /\.js$|\.html$|\.css/, //匹配文件名
  //       threshold: 10240, //对超过10k的数据进行压缩
  //       deleteOriginalAssets: false //是否删除原文件
  //   }),
  
  webpackConfig.plugins.push(new BundleAnalyzerPlugin({
    analyzerMode: "server",
    analyzerHost: "127.0.0.1",
    analyzerPort: 9999, // 运行后的端口号
    reportFilename: "report.html",
    defaultSizes: "parsed",
    openAnalyzer: true,// 在默认浏览器中是否自动打开报告 默认为true
    generateStatsFile: false,
    statsFilename: "stats.json",
    statsOptions: null,
    logLevel: "info"
  }))
}

module.exports = webpackConfig
